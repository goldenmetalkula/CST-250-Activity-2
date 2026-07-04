/*
 * Vijesh Agarwal
 * CST-250
 * 7/3/2026
 * Chess Board Project
 * Activity 2
 */

using ChessBoardClassLibrary.Models;

namespace ChessBoardClassLibrary.Services.BusinessLogicLayer
{
    public class BoardLogic
    {
        /// <summary>
        /// Reset the board by setting the cell properties back to default.
        /// Encapsulate this method so it can only be called from this class.
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        private BoardModel ResetBoard(BoardModel board)
        {
            // Use a foreach loop to iterate over every cell
            foreach (CellModel cell in board.Grid)
            {
                // Set the properties to their defaults
                cell.IsLegalNextMove = false;
                cell.PieceOccupyingCell = "";
            }
            // Return the board back to the presentation layer
            return board;
        }

        /// <summary>
        /// Check if a row/column location is on the board.
        /// Encapsulate this method so it can only be called from this class.
        /// </summary>
        /// <param name="board"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns></returns>
        private bool IsOnBoard(BoardModel board, int row, int col)
        {
            // Get the size of the board
            int size = board.Size;
            // Check if the row is on the board
            bool IsRowSafe = row >= 0 && row < size;
            // Check if the column is on the board
            bool IsColumnSafe = col >= 0 && col < size;
            // Return true if both row and column are safe
            return IsRowSafe && IsColumnSafe;
        }

        /// <summary>
        /// Mark the legal moves for the given piece and location
        /// </summary>
        /// <param name="board"></param>
        /// <param name="currentCell"></param>
        /// <param name="chessPiece"></param>
        /// <returns></returns>
        public BoardModel MarkLegalMoves(BoardModel board, CellModel currentCell, string chessPiece)
        {
            // Reset the board
            board = ResetBoard(board);

            // Use a switch statement to determine the behavior of the piece
            switch (chessPiece.ToLower())
            {
                case "knight":
                    board.Grid[currentCell.Row, currentCell.Column].PieceOccupyingCell = "N";
                    board = MarkValidKnightMoves(board, currentCell);
                    break;

                case "rook":
                    board.Grid[currentCell.Row, currentCell.Column].PieceOccupyingCell = "R";
                    board = MarkValidRookMoves(board, currentCell);
                    break;

                case "bishop":
                    board.Grid[currentCell.Row, currentCell.Column].PieceOccupyingCell = "B";
                    board = MarkValidBishopMoves(board, currentCell);
                    break;

                case "queen":
                    board.Grid[currentCell.Row, currentCell.Column].PieceOccupyingCell = "Q";
                    board = MarkValidQueenMoves(board, currentCell);
                    break;

                case "king":
                    board.Grid[currentCell.Row, currentCell.Column].PieceOccupyingCell = "K";
                    board = MarkValidKingMoves(board, currentCell);
                    break;

                default:
                    // If the piece is not valid, return the board as is
                    return board;
            }
            // Return the updated board
            return board;
        } // End of MarkLegalMoves method

        /// <summary>
        /// Mark the valid moves for the knight.
        /// Access modifier is private - meaning this method is encapsulated within the
        /// BoardLogic class and cannot be accessed directly outside the class.
        /// </summary>
        /// <param name="board"></param>
        /// <param name="currentCell"></param>
        /// <returns></returns>
        private BoardModel MarkValidKnightMoves(BoardModel board, CellModel currentCell)
        {
            // Possible moves for knight row
            int[] knightRowMoves = { 2, 1, -1, -2, -2, -1, 1, 2 };
            // Possible moves for knight column
            int[] knightColMoves = { 1, 2, 2, 1, -1, -2, -2, -1 };

            // Loop through the knight's moves
            for (int i = 0; i < knightRowMoves.Length; i++)
            {
                // Check if each move is on the board
                if (IsOnBoard(board, currentCell.Row + knightRowMoves[i], currentCell.Column + knightColMoves[i]))
                {
                    // If the cell is on the board, label it as a possible move for the knight
                    board.Grid[currentCell.Row + knightRowMoves[i], currentCell.Column + knightColMoves[i]].IsLegalNextMove = true;
                }
            }
            return board;
        }

        /// <summary>
        /// Mark the valid moves for the rook.
        /// The rook can move vertically or horizontally any number of squares.
        /// </summary>
        /// <param name="board"></param>
        /// <param name="currentCell"></param>
        /// <returns></returns>
        private BoardModel MarkValidRookMoves(BoardModel board, CellModel currentCell)
        {
            // Check all cells in the same row (horizontal moves)
            for (int col = 0; col < board.Size; col++)
            {
                if (col != currentCell.Column)
                {
                    board.Grid[currentCell.Row, col].IsLegalNextMove = true;
                }
            }

            // Check all cells in the same column (vertical moves)
            for (int row = 0; row < board.Size; row++)
            {
                if (row != currentCell.Row)
                {
                    board.Grid[row, currentCell.Column].IsLegalNextMove = true;
                }
            }
            return board;
        }

        /// <summary>
        /// Mark the valid moves for the bishop.
        /// The bishop can move diagonally any number of squares.
        /// </summary>
        /// <param name="board"></param>
        /// <param name="currentCell"></param>
        /// <returns></returns>
        private BoardModel MarkValidBishopMoves(BoardModel board, CellModel currentCell)
        {
            // Four diagonal directions: (rowDelta, colDelta)
            int[] rowDirections = { 1, 1, -1, -1 };
            int[] colDirections = { 1, -1, 1, -1 };

            for (int d = 0; d < 4; d++)
            {
                int row = currentCell.Row + rowDirections[d];
                int col = currentCell.Column + colDirections[d];

                // Keep moving in the diagonal direction until off the board
                while (IsOnBoard(board, row, col))
                {
                    board.Grid[row, col].IsLegalNextMove = true;
                    row += rowDirections[d];
                    col += colDirections[d];
                }
            }
            return board;
        }

        /// <summary>
        /// Mark the valid moves for the queen.
        /// The queen combines rook and bishop moves.
        /// </summary>
        /// <param name="board"></param>
        /// <param name="currentCell"></param>
        /// <returns></returns>
        private BoardModel MarkValidQueenMoves(BoardModel board, CellModel currentCell)
        {
            // Queen moves like rook + bishop
            board = MarkValidRookMoves(board, currentCell);
            board = MarkValidBishopMoves(board, currentCell);
            return board;
        }

        /// <summary>
        /// Mark the valid moves for the king.
        /// The king can move one square in any direction.
        /// </summary>
        /// <param name="board"></param>
        /// <param name="currentCell"></param>
        /// <returns></returns>
        private BoardModel MarkValidKingMoves(BoardModel board, CellModel currentCell)
        {
            // All 8 possible directions for the king
            int[] rowMoves = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] colMoves = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int i = 0; i < rowMoves.Length; i++)
            {
                int newRow = currentCell.Row + rowMoves[i];
                int newCol = currentCell.Column + colMoves[i];

                if (IsOnBoard(board, newRow, newCol))
                {
                    board.Grid[newRow, newCol].IsLegalNextMove = true;
                }
            }
            return board;
        }

    }
}