using System.Windows;
using System.Windows.Controls;
using Sudoku.ViewModels;

namespace Sudoku.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnNumberSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Versuche, den DataContext als SudokuMainViewModel zu casten
            var viewModel = DataContext as SudokuMainViewModel;

            // Überprüfe, ob das sender-Objekt eine ListBox ist
            if (sender is ListBox listBox)
            {
                // Hole das aktuell ausgewählte Element der ListBox als string
                var selectedNumber = listBox.SelectedItem as string;

                // Setze die ausgewählte Zahl im ViewModel
                viewModel.SelectedNumber = selectedNumber;

                // Rufe die Methode im ViewModel auf
                viewModel.UpdateButtonStyle();
            }
        }

        private void Options_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var viewModel = DataContext as SudokuMainViewModel;

            if (sender is ListBox listBox)
            {
                var selectedItem = listBox.SelectedItem as string;
                viewModel.SelectedGrad = selectedItem;
                viewModel.StartNewGame(viewModel.SelectedGrad);
            }
        }
    }
}
