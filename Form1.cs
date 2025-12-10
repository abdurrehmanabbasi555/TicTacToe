using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        // UI Buttons (3x3 Grid)
        Button[,] buttons = new Button[3, 3];

        // Game Memory (X, O, or empty)
        char[,] gameBoard = new char[3, 3];

        bool isXTurn = true;   // true = X turn, false = O turn
        int moveCount = 0;

        bool singlePlayer = false; // Toggle computer mode

        public Form1()
        {
            InitializeComponent();

            this.Text = "Tic Tac Toe";
            this.ClientSize = new Size(350, 450);

            CreateBoard();
            CreateResetButton();
            CreateSinglePlayerToggle();
        }

        // -------------------------------
        // CREATE GAME BOARD (UI)
        // -------------------------------
        void CreateBoard()
        {
            int size = 90;
            int gap = 10;

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Button btn = new Button();

                    btn.Size = new Size(size, size);
                    btn.Font = new Font("Arial", 24, FontStyle.Bold);
                    btn.Location = new Point(
                        gap + col * (size + gap),
                        gap + row * (size + gap)
                    );

                    // Store position inside button
                    btn.Tag = new Point(row, col);

                    // Click Event
                    btn.Click += ButtonClick;

                    buttons[row, col] = btn;
                    gameBoard[row, col] = '\0';

                    this.Controls.Add(btn);
                }
            }
        }

        // -------------------------------
        // RESET BUTTON
        // -------------------------------
        void CreateResetButton()
        {
            Button reset = new Button();
            reset.Text = "Reset Game";
            reset.Size = new Size(280, 40);
            reset.Location = new Point(30, 350);
            reset.Click += (s, e) => ResetGame();

            this.Controls.Add(reset);
        }

        // -------------------------------
        // SINGLE PLAYER TOGGLE
        // -------------------------------
        void CreateSinglePlayerToggle()
        {
            CheckBox toggle = new CheckBox();
            toggle.Text = "Single Player (Play vs Computer)";
            toggle.AutoSize = true;
            toggle.Location = new Point(30, 320);

            toggle.CheckedChanged += (s, e) =>
            {
                singlePlayer = toggle.Checked;
                ResetGame();
            };

            this.Controls.Add(toggle);
        }

        // -------------------------------
        // PLAYER MOVE LOGIC
        // -------------------------------
        void ButtonClick(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            Point position = (Point)clickedButton.Tag;

            int row = position.X;
            int col = position.Y;

            // Stop if cell already filled
            if (gameBoard[row, col] != '\0')
                return;

            // Place X or O
            if (isXTurn)
            {
                gameBoard[row, col] = 'X';
                clickedButton.Text = "X";
            }
            else
            {
                gameBoard[row, col] = 'O';
                clickedButton.Text = "O";
            }

            clickedButton.Enabled = false;
            moveCount++;

            // Winner Check
            if (CheckWinner(gameBoard[row, col]))
            {
                MessageBox.Show(gameBoard[row, col] + " Wins!");
                DisableButtons();
                return;
            }

            // Draw Check
            if (moveCount == 9)
            {
                MessageBox.Show("It's a Draw!");
                return;
            }

            // Switch Turn
            isXTurn = !isXTurn;

            // If single player & computer's turn → Make AI move
            if (singlePlayer && !isXTurn)
            {
                ComputerMove();
            }
        }

        // -------------------------------
        // COMPUTER (AI) MOVE LOGIC
        // -------------------------------
        void ComputerMove()
        {
            Random rnd = new Random();

            // Find all empty cells
            var emptyCells = Enumerable.Range(0, 9)
                .Select(i => new Point(i / 3, i % 3))
                .Where(p => gameBoard[p.X, p.Y] == '\0')
                .ToList();

            if (emptyCells.Count == 0)
                return;

            // Pick random empty cell
            var move = emptyCells[rnd.Next(emptyCells.Count)];

            int r = move.X;
            int c = move.Y;

            gameBoard[r, c] = 'O';
            buttons[r, c].Text = "O";
            buttons[r, c].Enabled = false;
            moveCount++;

            if (CheckWinner('O'))
            {
                MessageBox.Show("Computer Wins!");
                DisableButtons();
                return;
            }

            if (moveCount == 9)
            {
                MessageBox.Show("It's a Draw!");
                return;
            }

            isXTurn = true;
        }

        // -------------------------------
        // WIN CHECK LOGIC
        // -------------------------------
        bool CheckWinner(char player)
        {
            for (int i = 0; i < 3; i++)
            {
                // Rows
                if (gameBoard[i, 0] == player &&
                    gameBoard[i, 1] == player &&
                    gameBoard[i, 2] == player)
                    return true;

                // Columns
                if (gameBoard[0, i] == player &&
                    gameBoard[1, i] == player &&
                    gameBoard[2, i] == player)
                    return true;
            }

            // Diagonals
            if (gameBoard[0, 0] == player &&
                gameBoard[1, 1] == player &&
                gameBoard[2, 2] == player)
                return true;

            if (gameBoard[0, 2] == player &&
                gameBoard[1, 1] == player &&
                gameBoard[2, 0] == player)
                return true;

            return false;
        }

        // -------------------------------
        // DISABLE BOARD
        // -------------------------------
        void DisableButtons()
        {
            foreach (Button btn in buttons)
                btn.Enabled = false;
        }

        // -------------------------------
        // RESET GAME
        // -------------------------------
        void ResetGame()
        {
            moveCount = 0;
            isXTurn = true;

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    gameBoard[r, c] = '\0';
                    buttons[r, c].Text = "";
                    buttons[r, c].Enabled = true;
                }
            }
        }
    }
}
