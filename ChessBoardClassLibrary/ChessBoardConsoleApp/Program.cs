/*
 * Vijesh Agarwal
 * CST-250
 * 7/3/2026
 * Chess Board Project
 * Activity 2
 */

using ChessBoardClassLibrary.Models;
using ChessBoardClassLibrary.Services.BusinessLogicLayer;

//----------------------------------------------------------
// Start of Main Method
//----------------------------------------------------------

// Declare and initialize
string piece = "";
Tuple<int, int>? result;
BoardLogic boardLogic = new BoardLogic();

// Print a welcome message for the user
Console.WriteLine("Hello, Chess Players!");

// Create a new chess board
BoardModel board = new BoardModel(8);

// Show the empty board
Utility.PrintBoard(board);

// Prompt the user for the type of chess piece
bool validPiece = false;
while (!validPiece)
{
    Console.Write("Enter the type of piece you want to place (Knight, Rook, Bishop, Queen, King): ");
    piece = Console.ReadLine() ?? "";

    string pieceLower = piece.ToLower();
    if (pieceLower == "knight" || pieceLower == "rook" ||
        pieceLower == "bishop" || pieceLower == "queen" || pieceLower == "king")
    {
        validPiece = true;
    }
    else
    {
        Console.WriteLine("Invalid piece. Please enter Knight, Rook, Bishop, Queen, or King.");
    }
}

// Prompt the user for the location of the chess piece
result = Utility.GetRowAndCol(board.Size);

// Mark the legal moves based on the input
board = boardLogic.MarkLegalMoves(board, board.Grid[result.Item1, result.Item2], piece);

// Print out the new chess board
Utility.PrintBoard(board);

//----------------------------------------------------------
// End of Main Method
//----------------------------------------------------------

//----------------------------------------------------------
// Define a utility class
//----------------------------------------------------------
public static class Utility
{
    /// <summary>
    /// Print the given board to the console with outlines, column headers, and row numbers.
    /// </summary>
    /// <param name="board"></param>
    internal static void PrintBoard(BoardModel board)
    {
        // Print column headers
        Console.Write("    ");
        for (int col = 0; col < board.Size; col++)
        {
            Console.Write($" {col}  ");
        }
        Console.WriteLine();

        // Print top border
        Console.Write("   ");
        for (int col = 0; col < board.Size; col++)
        {
            Console.Write("+---");
        }
        Console.WriteLine("+");

        // Loop over the rows of the board
        for (int row = 0; row < board.Size; row++)
        {
            // Print row number
            Console.Write($" {row} ");

            // Loop over the columns of the board
            for (int col = 0; col < board.Size; col++)
            {
                // Get the current cell from the grid
                CellModel cell = board.Grid[row, col];

                // Check if the current cell is a legal move
                if (cell.IsLegalNextMove)
                {
                    Console.Write("| + ");
                }
                // Check if there is a piece occupying the cell
                else if (cell.PieceOccupyingCell != "")
                {
                    Console.Write($"| {cell.PieceOccupyingCell} ");
                }
                else
                {
                    Console.Write("|   ");
                }
            }
            Console.WriteLine("|");

            // Print row separator
            Console.Write("   ");
            for (int col = 0; col < board.Size; col++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");
        }
    } // End of PrintBoard method

    /// <summary>
    /// Get the row and column for the piece, with input validation.
    /// </summary>
    /// <param name="boardSize"></param>
    /// <returns></returns>
    internal static Tuple<int, int> GetRowAndCol(int boardSize)
    {
        int row = -1;
        int col = -1;

        // Validate row input
        bool validRow = false;
        while (!validRow)
        {
            Console.Write("Enter the row number of the piece (0-" + (boardSize - 1) + "): ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out row) && row >= 0 && row < boardSize)
            {
                validRow = true;
            }
            else
            {
                Console.WriteLine($"Invalid row. Please enter a number between 0 and {boardSize - 1}.");
            }
        }

        // Validate column input
        bool validCol = false;
        while (!validCol)
        {
            Console.Write("Enter the column number of the piece (0-" + (boardSize - 1) + "): ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out col) && col >= 0 && col < boardSize)
            {
                validCol = true;
            }
            else
            {
                Console.WriteLine($"Invalid column. Please enter a number between 0 and {boardSize - 1}.");
            }
        }

        // Return the data
        return Tuple.Create(row, col);
    }

} // End of Utility class