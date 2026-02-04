using Sudoku.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Sudoku.ViewModels
{
    public class SudokuMainViewModel : INotifyPropertyChanged
    {
        #region
        private SudokuModel _sudokuModel;
        private LabelModel _labels;
        private ObservableCollection<string> _numbers;
        private ObservableCollection<string> _options;
        private ObservableCollection<int> buttonId = new ObservableCollection<int>();
        private ObservableCollection<int> buttonNotInGroup = new ObservableCollection<int>();
        private string _visi;
        private string _OptionsVisi;
        private string _gameOver;
        private string _selectedNumber;
        private string _selectedGrad;
        private static readonly Brush NoColor = Brushes.Transparent;
        private static readonly Brush IncorrectColor = new SolidColorBrush(Color.FromArgb(60, 255, 0, 0)); // Semi-transparent Black
        private static readonly Brush DoneColor = new SolidColorBrush(Color.FromArgb(60, 0, 255, 0)); // Semi-transparent Green
        private static readonly Brush HighlightColor = new SolidColorBrush(Color.FromArgb(100, 255, 215, 0)); // Transparent Gold
        private double chance ;
        private int buttonsCount;




        // Collection für die Sudoku-Buttons
        public ObservableCollection<SudokuButton> SudokuButtons { get; set; }

        // Collection der verfügbaren Zahlen
        public ObservableCollection<string> Numbers { 
            get => _numbers;
            set 
            {
                _numbers = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<string> Options
        {
            get => _options;
            set
            {
                _options = value;
                OnPropertyChanged();
            }
        }

        // Instanz des LabelModel
        public LabelModel Labels
        {
            get => _labels;
            set
            {
                _labels = value;
                OnPropertyChanged();
            }
        }

        // Sichtbarkeits-Eigenschaft
        public string Visi
        {
            get => _visi;
            set
            {
                _visi = value;
                OnPropertyChanged();
            }
        }

        public string OptionsVisi
        {
            get => _OptionsVisi;
            set
            {
                _OptionsVisi = value;
                OnPropertyChanged();
            }
        }
        // Ausgewählte Zahl
        public string SelectedNumber
        {
            get => _selectedNumber;
            set
            {
                _selectedNumber = value;
                OnPropertyChanged();
            }
        }

        public string SelectedGrad
        {
            get => _selectedGrad;
            set
            {
                _selectedGrad = value;
                OnPropertyChanged();
            }
        }


        // Anzahl der Fehlversuche
        public int ErrorCount { get; private set; }
        public string GameOver
        {
            get => _gameOver;
            set
            {
                _gameOver = value;
                OnPropertyChanged();
            }
        }

        // Befehle
        public ICommand NewGameCommand { get; }
        public ICommand ButtonClickCommand { get; }
        #endregion

        // Konstruktor
        public SudokuMainViewModel()
        {                   
            NewGameCommand = new RelayCommand<object>(param => NewGame());
            ButtonClickCommand = new RelayCommand<object>(param => OnButtonClick(param));
            StartNewGame("Leicht");
            Options = new ObservableCollection<string> { "Schwer", "Mittel", "Leicht" };
            OptionsVisi = "Hidden";

        }
        private void NewGame()
        {
            OptionsVisi = "Visible";
            chance = 0;
            buttonsCount = 0;
        }

        public void StartNewGame(string schwierigkeit)
        {
            if (schwierigkeit == "Leicht")
            {
                chance = 0.9;
                buttonsCount = 25;
            }
            else if (schwierigkeit == "Mittel")
            {
                chance = 0.5;
                buttonsCount = 20;
            }
            else if(schwierigkeit == "Schwer")
            {
                chance = 0.1;
                buttonsCount = 12;
            }
            GameOver = "Hidden";
            SudokuButtons = new ObservableCollection<SudokuButton>();
            _sudokuModel = new SudokuModel();
            SelectedNumber = null; // Keine Zahl initial ausgewählt
            InitializeBlocks();
            InitializeNumbers();
            InitializeLabels();
            SelectedGrad = null;
            OptionsVisi = "Hidden";

        }

        // Initialisiert die Labels
        private void InitializeLabels()
        {
            Labels = new LabelModel
            {
                LabelContent1 = FormatLabelContent(_sudokuModel.SolvedBoard[0, 2], _sudokuModel.SolvedBoard[0, 3]),                                 //Btn3 + Btn4
                LabelContent2 = FormatLabelContent(_sudokuModel.SolvedBoard[0, 5], _sudokuModel.SolvedBoard[0, 6]),                                 //Btn6 + Btn7
                LabelContent3 = FormatLabelContent(_sudokuModel.SolvedBoard[0, 7], _sudokuModel.SolvedBoard[1, 7], _sudokuModel.SolvedBoard[1, 8]), //Btn8 + Btn17 +Btn18

                LabelContent4 = FormatLabelContent(_sudokuModel.SolvedBoard[2, 0], _sudokuModel.SolvedBoard[3, 0]),                                 //Btn19 + Btn28 
                LabelContent5 = FormatLabelContent(_sudokuModel.SolvedBoard[2, 4], _sudokuModel.SolvedBoard[3, 4]),                                 //Btn23 + Btn32
                LabelContent6 = FormatLabelContent(_sudokuModel.SolvedBoard[2, 5], _sudokuModel.SolvedBoard[2, 6], _sudokuModel.SolvedBoard[3, 6]),  //Btn24 + Btn25 + Btn34
                LabelContent7 = FormatLabelContent(_sudokuModel.SolvedBoard[2, 8], _sudokuModel.SolvedBoard[3, 8]),                                 //Btn27 + Btn36

                LabelContent8 = FormatLabelContent(_sudokuModel.SolvedBoard[4, 2], _sudokuModel.SolvedBoard[4, 3]),                                 //Btn39 + Btn40
                LabelContent9 = FormatLabelContent(_sudokuModel.SolvedBoard[4, 5], _sudokuModel.SolvedBoard[4, 6]),                                   //Btn42 + Btn43

                LabelContent10 = FormatLabelContent(_sudokuModel.SolvedBoard[5, 0], _sudokuModel.SolvedBoard[6, 0]),                                 //Btn46 + Btn55
                LabelContent11 = FormatLabelContent(_sudokuModel.SolvedBoard[5, 2], _sudokuModel.SolvedBoard[6, 2], _sudokuModel.SolvedBoard[6, 3]),//Btn48 + Btn57 + Btn58
                LabelContent12 = FormatLabelContent(_sudokuModel.SolvedBoard[5, 4], _sudokuModel.SolvedBoard[6, 4]),                                //Btn50 + Btn59
                LabelContent13 = FormatLabelContent(_sudokuModel.SolvedBoard[5, 8], _sudokuModel.SolvedBoard[6, 8]),                                //Btn54 + Btn63

                LabelContent14 = FormatLabelContent(_sudokuModel.SolvedBoard[7, 0], _sudokuModel.SolvedBoard[7, 1], _sudokuModel.SolvedBoard[8, 1]),//Btn64 + Btn65 + Btn74
                LabelContent15 = FormatLabelContent(_sudokuModel.SolvedBoard[8, 2], _sudokuModel.SolvedBoard[8, 3]),                                //Btn75 + Btn76
                LabelContent16 = FormatLabelContent(_sudokuModel.SolvedBoard[8, 5], _sudokuModel.SolvedBoard[8, 6]),                                //Btn78 + Btn79

                InfoLabel = "Sudokul",
                FehlerLabel = string.Empty
            };
        }

        // Initialisiert die Sudoku-Buttons
        private void InitializeBlocks()
        {
            SudokuButtons.Clear(); // Bestehende Buttons löschen
            ErrorCount = 0;
            Visi = "Visible";

            // Erstellen und Initialisieren der Buttons
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    SudokuButton button = new SudokuButton
                    {
                        Row = row,
                        Col = col,
                        ButtonFontSize = 24,
                        Content = string.Empty, // Standardinhalt ist leer
                        IsEnabled = true,      
                        ButtonForeground = Brushes.Black,
                        ButtonBackground = NoColor,
                        ButtonFontWeight = FontWeights.Bold,
                    };
                    buttonId.Add((row * 9 + col) + 1);
                    SudokuButtons.Add(button);
                }
            }

            // Definiere Gruppen von Buttons
            var buttonGroups = new List<List<int[]>>
    {
        new List<int[]> { new[] {0, 2}, new[] {0, 3} }, // Gruppe 1
        new List<int[]> { new[] {0, 5}, new[] {0, 6} }, // Gruppe 2
        new List<int[]> { new[] {0, 7}, new[] {1, 7}, new[] {1, 8} }, // Gruppe 3
        new List<int[]> { new[] {2, 0}, new[] {3, 0} }, // Gruppe 4
        new List<int[]> { new[] {2, 4}, new[] {3, 4} }, // Gruppe 5
        new List<int[]> { new[] {2, 5}, new[] {2, 6}, new[] {3, 6} }, // Gruppe 6
        new List<int[]> { new[] {2, 8}, new[] {3, 8} }, // Gruppe 7
        new List<int[]> { new[] {4, 2}, new[] {4, 3} }, // Gruppe 8
        new List<int[]> { new[] {4, 5}, new[] {4, 6} }, // Gruppe 9
        new List<int[]> { new[] {5, 0}, new[] {6, 0} }, // Gruppe 10
        new List<int[]> { new[] {5, 2}, new[] {6, 2}, new[] {6, 3} }, // Gruppe 11
        new List<int[]> { new[] {5, 4}, new[] {6, 4} }, // Gruppe 12
        new List<int[]> { new[] {5, 8}, new[] {6, 8} }, // Gruppe 13
        new List<int[]> { new[] {7, 0}, new[] {7, 1}, new[] {8, 1} }, // Gruppe 14
        new List<int[]> { new[] {8, 2}, new[] {8, 3} }, // Gruppe 15
        new List<int[]> { new[] {8, 5}, new[] {8, 6} } // Gruppe 16
    };
            // Berechne alle Button-IDs, die in den Gruppen enthalten sind
            var groupedButtonIndices = new HashSet<int>();
            foreach (var group in buttonGroups)
            {
                foreach (var coords in group)
                {
                    int index = coords[0] * 9 + coords[1] + 1;
                    groupedButtonIndices.Add(index);
                }
            }

            // Berechne die nicht enthaltenen Buttons
            buttonNotInGroup = new ObservableCollection<int>(buttonId.Where(index => !groupedButtonIndices.Contains(index)));

            var random = new Random();

            // Liste von sichtbaren Button-Indizes
            var visibleButtonsIndices = new HashSet<int>();

            // Für jede Gruppe, wähle einen Button aus
            foreach (var group in buttonGroups)
            {
                var availableButtons = group.Select(coords => coords[0] * 9 + coords[1]).ToList();
                if (availableButtons.Count > 0)
                {
                    // Bestimme zufällig, ob ein Button angezeigt wird
                    if (random.NextDouble() < chance) //  Wahrscheinlichkeit
                    {
                        // Wähle zufällig einen Button aus der Gruppe
                        int selectedButton = availableButtons[random.Next(availableButtons.Count)];
                        visibleButtonsIndices.Add(selectedButton);
                    }
                }
            }

            //Button - Inhalte aus Gruppen zufällig setzen und Status aktualisieren
            foreach (var index in visibleButtonsIndices)
            {
                int row = index / 9;
                int col = index % 9;
                var button = SudokuButtons[index];
                button.Content = _sudokuModel.SolvedBoard[row, col];
                button.IsEnabled = false;
                button.ButtonBackground = DoneColor;
            }

            var buttonsToPlace = buttonNotInGroup.OrderBy(x => random.Next(0,82)).Take(buttonsCount).ToList();
            foreach (var buttonIndex in buttonsToPlace)
            {
                int row = (buttonIndex - 1) / 9;
                int col = (buttonIndex - 1) % 9;

                var button = SudokuButtons[buttonIndex - 1];
                button.Content = _sudokuModel.SolvedBoard[row, col];
                button.IsEnabled = false;
                button.ButtonBackground = DoneColor;
            }

            OnPropertyChanged(nameof(SudokuButtons)); // UI über Änderungen benachrichtigen
        }

        // Initialisiert die verfügbaren Zahlen
        private void InitializeNumbers()
        {
            Numbers = new ObservableCollection<string>
            {
                "1", "2", "3", "4", "5", "6", "7", "8", "9"
            };
        }

        // Aktualisiert den Stil der Buttons basierend auf der ausgewählten Zahl

        public void UpdateButtonStyle()
        {
            Labels.InfoLabel = string.Empty;

            if (string.IsNullOrEmpty(SelectedNumber))
                return;
            int count = SudokuButtons.Count(button => button.Content == "1");

            foreach (var button in SudokuButtons)
            {
                if (!button.IsEnabled)
                {
                    if (button.Content == SelectedNumber)
                    {
                        button.ButtonFontWeight = FontWeights.Bold;
                        button.ButtonFontSize = 32;
                        button.ButtonBackground = HighlightColor;
                        button.ButtonForeground = Brushes.Red;
                    }

                    else
                    {
                        button.ButtonFontWeight = FontWeights.Normal;
                        button.ButtonFontSize = 24;
                        button.ButtonForeground = Brushes.Black;
                        button.ButtonBackground = DoneColor;
                    }
                }
                else
                {
                    button.ButtonBackground = NoColor;
                }
            }
        }


        // Überprüft den Wert des Buttons gegen das gelöste Sudoku-Board
        public void CheckButtonValueAgainstSolvedBoard(int row, int col)
        {
            var button = SudokuButtons[row * 9 + col];
            string solvedBoardValue = _sudokuModel.SolvedBoard[row, col];

            if (SelectedNumber != null)
            {
                if (button.IsEnabled)
                {
                    if (SelectedNumber == solvedBoardValue)
                    {
                        UpdateCellValue(row, col);
                    }
                    else
                    {
                        Labels.InfoLabel = "Falsch !!";
                        ErrorCount++;
                        Labels.FehlerLabel = $"{ErrorCount} Fehler";
                        button.ButtonBackground = IncorrectColor;

                        if (ErrorCount >= 5)
                        {
                            GameOver = "Visible";
                            Labels.InfoLabel = $"Spiel beendet!\nDu hast {ErrorCount} Fehler gemacht";
                            Labels.FehlerLabel = string.Empty;
                            Visi = "Hidden";
                        }
                    }
                }
                else
                {
                    Labels.InfoLabel = "Wähle eine leer Zelle aus";
                }
            }
            else
            {
                Labels.InfoLabel = "Wähle zuerst eine Zahl";
            }

            // Überprüfen, ob das Spiel gewonnen wurde
            if (SudokuButtons.All(btn => !btn.IsEnabled) )
            {
                Labels.InfoLabel = "Herzlichen Glückwunsch!";
                Labels.FehlerLabel = $"Du hast das Sudoku\nmit {ErrorCount} Fehler gelöst!";
                Visi = "Hidden";
                GameOver = "Visible";
            }
        }

        // Aktualisiert den Zellwert und setzt den Button-Status
        private void UpdateCellValue(int row, int col)
        {
            var button = SudokuButtons[row * 9 + col];
            string solvedValue = _sudokuModel.SolvedBoard[row, col];
            button.Content = SelectedNumber; // Setze den Inhalt auf die ausgewählte Zahl
            button.ButtonFontWeight = FontWeights.Bold;
            button.ButtonForeground = Brushes.Red;
            button.ButtonFontSize = 32;
            button.ButtonBackground = HighlightColor;
            Labels.InfoLabel = "Richtig !!";
            button.IsEnabled = false; // Deaktiviere den Button
                                      
            // Zähle die Anzahl der Buttons mit dem gleichen Wert wie SelectedNumber
            int count = SudokuButtons.Count(buttonx=> buttonx.Content == SelectedNumber);
            if (count == 9)
            {
                Labels.InfoLabel = $"Richtig !!!!!!\nAlle {SelectedNumber} sind aufgedeckt";

                // Ändere die Hintergrundfarbe aller Buttons mit SelectedNumber auf eine spezielle Farbe
                foreach (var buttonx in SudokuButtons)
                {
                    if (buttonx.Content == SelectedNumber)
                    {
                        buttonx.ButtonBackground = DoneColor; // Hintergrundfarbe für vollständig aufgedeckte Zahlen

                    }
                }
                Numbers.Remove(SelectedNumber);
            }
        }


        // Event zur Benachrichtigung von Änderungen an Eigenschaften
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }


        #region  Formatierungshilfsmethoden für Label-Inhalte
        private string FormatLabelContent(string value1, string value2)
        {
            return FormatLabelContent(new[] { value1, value2 });
        }

        private string FormatLabelContent(string value1, string value2, string value3)
        {
            return FormatLabelContent(new[] { value1, value2, value3 });
        }

        private string FormatLabelContent(IEnumerable<string> values)
        {
            var sum = values
                .Select(v => int.TryParse(v, out var num) ? num : 0)
                .Sum();

            return sum.ToString();
        }
        #endregion
        
        
        // Button-Klick-Ereignis
        private void OnButtonClick(object parameter)
        {
            if (parameter is SudokuButton clickedButton)
            {
                CheckButtonValueAgainstSolvedBoard(clickedButton.Row, clickedButton.Col);
            }
        }
    }
}
