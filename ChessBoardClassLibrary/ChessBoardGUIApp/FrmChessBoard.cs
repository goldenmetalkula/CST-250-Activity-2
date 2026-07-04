/*
 * Vijesh Agarwal
 * CST-250
 * 7/3/2026
 * Chess Board Project
 * Activity 2
 */

using ChessBoardClassLibrary.Models;
using ChessBoardClassLibrary.Services.BusinessLogicLayer;

namespace ChessBoardGUIApp
{
    public partial class FrmChessBoard : Form
    {
        // Class level variables
        private BoardModel _board;
        private BoardLogic _boardLogic;
        // 2D array of buttons for the chess board
        private Button[,] _buttons;

        /// <summary>
        /// Default constructor for FrmChessBoard
        /// </summary>
        public FrmChessBoard()
        {
            InitializeComponent();

            // Initialize class level variables
            _board = new BoardModel(8);
            _boardLogic = new BoardLogic();
            _buttons = new Button[8, 8];

            // Set up the panel with buttons
            SetUpButtons();
        }

        /// <summary>
        /// Populate the panel control with buttons
        /// </summary>
        private void SetUpButtons()
        {
            // Calculate the size of each button based on the panel width and the number of buttons needed
            int buttonSize = pnlChessBoard.Width / _board.Size;
            // Set the panel to be square
            pnlChessBoard.Height = pnlChessBoard.Width;

            // Use nested for loops to loop through the board's Grid
            for (int row = 0; row < _board.Size; row++)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    // Create a new button in the 2D array
                    _buttons[row, col] = new Button();
                    // Get the current button
                    Button button = _buttons[row, col];
                    // Set the size for the button
                    button.Width = buttonSize;
                    button.Height = buttonSize;
                    // Set the location of the button using the left and top sides
                    button.Left = row * buttonSize;
                    button.Top = col * buttonSize;
                    // Attach a click event handler to the button
                    button.Click += BtnSquareClickEH;
                    // Store the location of the button in the Tag property using a Point object
                    button.Tag = new Point(row, col);
                    // Set the text for the button
                    button.Text = $"{row},{col}";
                    // Apply checkerboard coloring
                    button.BackColor = (row + col) % 2 == 0 ? Color.White : Color.Gray;
                    // Add the button to the panel's controls
                    pnlChessBoard.Controls.Add(_buttons[row, col]);
                }
            }
        } // End of SetUpButtons method

        /// <summary>
        /// Click Event Handler for the chess board buttons
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSquareClickEH(object sender, EventArgs e)
        {
            // Make sure a piece is selected
            if (cmbChessPieces.SelectedItem == null)
            {
                MessageBox.Show("Please select a chess piece first.", "No Piece Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Declare and initialize
            Button button = (Button)sender;
#pragma warning disable CS8605 // Unboxing a possibly null value.
            Point point = (Point)button.Tag;
#pragma warning restore CS8605 // Unboxing a possibly null value.
            int row = point.X;
            int col = point.Y;
            string piece = cmbChessPieces.Text;

            // Show the user their choice
            MessageBox.Show($"You clicked on row {row} and column {col}");

            // Send the board, current cell, and piece to the business logic layer
            _board = _boardLogic.MarkLegalMoves(_board, _board.Grid[row, col], piece);

            // Update the buttons
            UpdateButtons();
        }

        private void InitializeComponent()
        {
            pnlChessBoard = new Panel();
            cmbChessPieces = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // pnlChessBoard
            // 
            pnlChessBoard.Location = new Point(57, 140);
            pnlChessBoard.Name = "pnlChessBoard";
            pnlChessBoard.Size = new Size(500, 500);
            pnlChessBoard.TabIndex = 0;
            pnlChessBoard.Paint += pnlChessBoard_Paint;
            // 
            // cmbChessPieces
            // 
            cmbChessPieces.FormattingEnabled = true;
            cmbChessPieces.Items.AddRange(new object[] { "King", "Queen", "Bishop", "Knight", "Rook" });
            cmbChessPieces.Location = new Point(563, 140);
            cmbChessPieces.Name = "cmbChessPieces";
            cmbChessPieces.Size = new Size(151, 28);
            cmbChessPieces.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 117);
            label1.Name = "label1";
            label1.Size = new Size(500, 20);
            label1.TabIndex = 1;
            label1.Text = "Select a chess piece and its location on the board and see the legal moves";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(595, 117);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "Pieces";
            // 
            // FrmChessBoard
            // 
            ClientSize = new Size(833, 638);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbChessPieces);
            Controls.Add(pnlChessBoard);
            Name = "FrmChessBoard";
            Text = "Chess Board";
            ResumeLayout(false);
            PerformLayout();

        }

        /// <summary>
        /// Update the text for each button based on the board
        /// </summary>
        private void UpdateButtons()
        {
            // Declare and initialize
            string piece;
            // Set up a dictionary to get the names of the chess pieces
            Dictionary<string, string> pieceMap = new Dictionary<string, string>
            {
                { "N", "Knight" },
                { "R", "Rook" },
                { "B", "Bishop" },
                { "Q", "Queen" },
                { "K", "King" }
            };

            // Loop through each cell in the grid to update the corresponding button
            for (int row = 0; row < _board.Size; ++row)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    if (_board.Grid[row, col].PieceOccupyingCell != "")
                    {
                        // Use the dictionary to get the name of the chess piece
                        piece = pieceMap[_board.Grid[row, col].PieceOccupyingCell];
                        // Update the text for the button
                        _buttons[row, col].Text = piece;
                        _buttons[row, col].BackColor = Color.Gold;
                    }
                    else if (_board.Grid[row, col].IsLegalNextMove)
                    {
                        // Set the text to show a legal move
                        _buttons[row, col].Text = "Legal Move";
                        _buttons[row, col].BackColor = Color.LightGreen;
                    }
                    else
                    {
                        // Clear the text for any other buttons and restore checkerboard color
                        _buttons[row, col].Text = "";
                        _buttons[row, col].BackColor = (row + col) % 2 == 0 ? Color.White : Color.Gray;
                    }
                }
            }
        } // End of UpdateButtons method

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private Panel pnlChessBoard;
        private ComboBox cmbChessPieces;
        private Label label1;
        private Label label2;

        private void pnlChessBoard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}