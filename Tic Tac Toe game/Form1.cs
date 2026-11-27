using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;



namespace Tic_Tac_Toe_game
{
    public partial class Form1 : Form
    {
        // true => Player 1 (X). false => Player 2 (O)
        private bool turn = true;
        private int turn_count = 0;

        // scores
        private int scorePlayer1 = 0;
        private int scorePlayer2 = 0;

        // quick access to the 3x3 grid buttons
        private Button[] boardButtons;

        public Form1()
        {
            InitializeComponent();

            // Map grid buttons (must match Designer names)
            boardButtons = new[] { button1, button2, button3, button4, button5, button6, button7, button8, button9 };

            // Init styles and labels
            foreach (var b in boardButtons)
            {
                b.Text = "";
                b.Enabled = true;
                b.BackColor = Color.FromArgb(245, 245, 245);
                b.ForeColor = Color.FromArgb(60, 60, 60);
            }

            UpdateTurnDisplay();
            UpdateScoreLabels();
        }

        // Handles grid button clicks and also (because Designer wired it) button10 (Play Again).
        private void button_click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            // If Play Again button (button10) wired here, start a new round and keep scores
            if (button == button10)
            {
                StartNewRound(keepScores: true);
                return;
            }

            // Only respond to grid buttons
            if (!boardButtons.Contains(button)) return;
            if (!button.Enabled) return;

            // Place symbol and color
            if (turn)
            {
                button.Text = "X";
                button.ForeColor = Color.FromArgb(255, 99, 130); // pink/red for X
            }
            else
            {
                button.Text = "O";
                button.ForeColor = Color.FromArgb(45, 90, 130); // dark blue for O
            }

            button.Enabled = false;
            turn_count++;

            char winner;
            int[] winningLine;
            CheckForWinner(out winner, out winningLine);

            if (winner != '\0')
            {
                // highlight winning buttons
                foreach (int i in winningLine)
                {
                    if (i >= 0 && i < boardButtons.Length)
                        boardButtons[i].BackColor = Color.FromArgb(255, 230, 235);
                }

                // update score and status
                if (winner == 'X')
                {
                    scorePlayer1++;
                    label2.Text = "Player One Wins";
                }
                else
                {
                    scorePlayer2++;
                    label2.Text = "Player Two Wins";
                }

                UpdateScoreLabels();
                DisableBoard();
            }
            else if (turn_count == 9)
            {
                label2.Text = "Match Draw!";
                DisableBoard();
            }
            else
            {
                // switch turn and update turn display
                turn = !turn;
                UpdateTurnDisplay();
            }
        }

        // Winner detection using out parameters for C# 7.3 compatibility
        private void CheckForWinner(out char winner, out int[] winningLine)
        {
            winner = '\0';
            winningLine = new int[0];

            string[] s = boardButtons.Select(b => b.Text).ToArray();

            int[][] combos = new int[][]
            {
                new int[] {0,1,2},
                new int[] {3,4,5},
                new int[] {6,7,8},
                new int[] {0,3,6},
                new int[] {1,4,7},
                new int[] {2,5,8},
                new int[] {0,4,8},
                new int[] {2,4,6}
            };

            foreach (int[] combo in combos)
            {
                int a = combo[0], b = combo[1], c = combo[2];
                if (!string.IsNullOrEmpty(s[a]) && s[a] == s[b] && s[b] == s[c])
                {
                    winner = s[a][0];
                    winningLine = combo;
                    return;
                }
            }
        }

        // Only disables the 3x3 grid buttons
        private void DisableBoard()
        {
            foreach (var b in boardButtons)
                b.Enabled = false;
        }

        // Reset Game (button11 wired to this in Designer)
        // This clears the board and keeps score (matches the "Play Again" semantics)
        private void reset_clk(object sender, EventArgs e)
        {
            StartNewRound(keepScores: true);
        }

        // Shared new-round logic
        private void StartNewRound(bool keepScores)
        {
            foreach (var b in boardButtons)
            {
                b.Enabled = true;
                b.Text = "";
                b.BackColor = Color.FromArgb(245, 245, 245);
                b.ForeColor = Color.FromArgb(60, 60, 60);
            }

            turn = true; // Player 1 starts each round (change if you want alternating)
            turn_count = 0;

            if (!keepScores)
            {
                scorePlayer1 = 0;
                scorePlayer2 = 0;
            }

            // Show current turn when board is cleared
            UpdateTurnDisplay();
            UpdateScoreLabels();
            label2.Text = ""; // clear status message
        }

        private void UpdateTurnDisplay()
        {
            // label1 is the header "Turn" in Designer; label2 we use for current player or messages
            label2.Text = turn ? "Player 1's Turn (X)" : "Player 2's Turn (O)";
        }

        private void UpdateScoreLabels()
        {
            // label5 and label6 exist in your Designer; reuse them to display scores
            label5.Text = string.Format("Player 1: {0}", scorePlayer1);
            label6.Text = string.Format("Player 2: {0}", scorePlayer2);
        }
    }
}