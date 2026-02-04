using System;
using System.ComponentModel;

namespace Sudoku.Models
{
    public class SudokuModel : INotifyPropertyChanged
    {
        private string[,] _board;
        private readonly Random _random = new Random();

        public string[,] Board
        {
            get => _board;
            set
            {
                _board = value;
                OnPropertyChanged(nameof(Board));
            }
        }

        public string[,] SolvedBoard { get; private set; }

        // Konstruktor, der das Sudoku-Modell initialisiert
        public SudokuModel()
        {
            SolvedBoard = GenerateSolvedBoard(); // Generiert ein gelöstes Sudoku-Board
        }

        // Generiert ein vollständig gelöstes Sudoku-Board
        private string[,] GenerateSolvedBoard()
        {
            string[,] board = new string[9, 9];
            FillBoard(board); // Füllt das Board mit gültigen Werten
            return board;
        }

        // Füllt das Board rekursiv mit gültigen Werten
        private bool FillBoard(string[,] board)
        {
            // Durchläuft jede Zelle des Boards
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (board[row, col] == null)
                    {
                        // Erzeugt eine zufällige Reihenfolge der Zahlen 1 bis 9
                        int[] numbers = GetRandomizedNumbers();

                        // Versucht, jede Zahl in die Zelle einzufügen
                        foreach (int num in numbers)
                        {
                            string value = num.ToString();
                            if (IsValid(board, row, col, value))
                            {
                                board[row, col] = value;
                                if (FillBoard(board)) // Rekursiver Aufruf
                                {
                                    return true;
                                }
                                board[row, col] = null; // Rückgängig machen
                            }
                        }
                        return false; // Keine gültigen Zahlen gefunden, zurück zum vorherigen Schritt
                    }
                }
            }
            return true; // Alle Zellen sind gefüllt
        }

        // Überprüft, ob ein Wert an der angegebenen Position gültig ist
        private bool IsValid(string[,] board, int row, int col, string value)
        {
            // Überprüft, ob der Wert bereits in der Zeile vorhanden ist
            for (int c = 0; c < 9; c++)
            {
                if (board[row, c] == value)
                {
                    return false;
                }
            }

            // Überprüft, ob der Wert bereits in der Spalte vorhanden ist
            for (int r = 0; r < 9; r++)
            {
                if (board[r, col] == value)
                {
                    return false;
                }
            }

            // Überprüft, ob der Wert bereits im 3x3-Block vorhanden ist
            int startRow = (row / 3) * 3;
            int startCol = (col / 3) * 3;
            for (int r = startRow; r < startRow + 3; r++)
            {
                for (int c = startCol; c < startCol + 3; c++)
                {
                    if (board[r, c] == value)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // Erzeugt eine zufällige Reihenfolge der Zahlen von 1 bis 9
        private int[] GetRandomizedNumbers()
        {
            int[] numbers = new int[9];
            for (int i = 0; i < 9; i++)
            {
                numbers[i] = i + 1;
            }

            // Mischt die Zahlen zufällig
            for (int i = numbers.Length - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }

            return numbers;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
