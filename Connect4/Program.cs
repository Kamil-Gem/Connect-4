using System.Web;

namespace Connect4
{
    public class Column : Button
    {
        public int[] tokens = new int[6]; 
        
    }

    public class Board
    {
        public List<Column> columns;
        public int playerPlaying;

        public Board(List<Column> columns)
        {
            this.columns = columns;
            playerPlaying = 1;

            for (int i = 0; i < columns.Count; i++)
            {
                this.columns[i].Click += getClick(i);
            }
        }

        public EventHandler getClick(int pos)
        {
            return (sender, e) =>
            {
                Functions.addColumn(playerPlaying, this.columns[pos].tokens);
                bool hello = Functions.checkWin(this);
                
                this.playerPlaying = (this.playerPlaying == 1) ? 2 : 1;

                // tell u whats in the column u clicked
                string temporary = "";
                foreach (int i in this.columns[pos].tokens)
                {
                    temporary += i.ToString();
                }
                MessageBox.Show(temporary);
            };
        }
    }
    static class Functions
    {
        public static int[] addColumn(int toAdd, int[] tokens)
        {
            for (int i = 0; i < 6; i++)
            {
                if (tokens[i] == 0)
                {
                    tokens[i] = toAdd;
                    return tokens;
                }
                
            }
            return tokens;
        }
        public static bool checkWin(Board Board)
        {
            List<Column> board = Board.columns;
            foreach (Column col in board)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (col.tokens[i] != 0
                        && col.tokens[i] == col.tokens[i+1] 
                        && col.tokens[i] == col.tokens[i + 2]
                        && col.tokens[i] == col.tokens[i + 3]
                        ) {
                        MessageBox.Show($"Player {Board.playerPlaying} has won, by a column win!");
                        return true; }
                }
            }

            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (board[j].tokens[i] != 0
                        && board[j].tokens[i] == board[j+1].tokens[i]
                        && board[j].tokens[i] == board[j + 2].tokens[i]
                        && board[j].tokens[i] == board[j + 3].tokens[i]
                        ) {
                        MessageBox.Show($"Player {Board.playerPlaying} has won, by a row win!");
                        return true; }
                }
            }
            return false;
        }
    }
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
