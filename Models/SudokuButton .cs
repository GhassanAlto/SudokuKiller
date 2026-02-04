using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Sudoku.Models
{
    public class SudokuButton : INotifyPropertyChanged
    {
        private int _row;
        private int _col;
        private int _buttonFontSize; 

        private string? _content;
        private bool _isEnabled;

        private Brush? _buttonForeground;
        private Brush? _buttonBackground;
        private FontWeight _buttonFontWeight;


        public int Row
        {
            get => _row;
            set
            {
                _row = value;
                OnPropertyChanged();
            }
        }
        public int Col
        {
            get => _col;
            set
            {
                _col = value;
                OnPropertyChanged();
            }
        }
        public int ButtonFontSize
        {
            get => _buttonFontSize;
            set
            {
                if (_buttonFontSize != value)
                {
                    _buttonFontSize = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Content
        {
            get => _content;
            set
            {
                _content = value;
                OnPropertyChanged();
            }
        }
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                _isEnabled = value;
                OnPropertyChanged();
            }
        }

        public Brush ButtonForeground
        {
            get => _buttonForeground;
            set
            {
                _buttonForeground = value;
                OnPropertyChanged();
            }
        }
        public Brush ButtonBackground
        {
            get => _buttonBackground;
            set
            {
                _buttonBackground = value;
                OnPropertyChanged();
            }
        }
        public FontWeight ButtonFontWeight
        {
            get => _buttonFontWeight;
            set
            {
                _buttonFontWeight = value;
                OnPropertyChanged();
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
