using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sudoku.Models
{
    public class LabelModel : INotifyPropertyChanged
    {
        #region Felder
        private string _labelContent1  = string.Empty;
        private string _labelContent2  = string.Empty;
        private string _labelContent3  = string.Empty;
        private string _labelContent4  = string.Empty;
        private string _labelContent5  = string.Empty;
        private string _labelContent6  = string.Empty;
        private string _labelContent7  = string.Empty;
        private string _labelContent8  = string.Empty;
        private string _labelContent9  = string.Empty;
        private string _labelContent10 = string.Empty;
        private string _labelContent11 = string.Empty;
        private string _labelContent12 = string.Empty;
        private string _labelContent13 = string.Empty;
        private string _labelContent14 = string.Empty;
        private string _labelContent15 = string.Empty;
        private string _labelContent16 = string.Empty;

        private string _infoLabel = string.Empty;
        private string _fehlerLabel = string.Empty;

        #region
        public string LabelContent1
        {
            get => _labelContent1;
            set
            {
                _labelContent1 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent2
        {
            get => _labelContent2;
            set
            {
                _labelContent2 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent3
        {
            get => _labelContent3;
            set
            {
                _labelContent3 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent4
        {
            get => _labelContent4;
            set
            {
                _labelContent4 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent5
        {
            get => _labelContent5;
            set
            {
                _labelContent5 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent6
        {
            get => _labelContent6;
            set
            {
                _labelContent6 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent7
        {
            get => _labelContent7;
            set
            {
                _labelContent7 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent8
        {
            get => _labelContent8;
            set
            {
                _labelContent8 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent9
        {
            get => _labelContent9;
            set
            {
                _labelContent9 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent10
        {
            get => _labelContent10;
            set
            {
                _labelContent10 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent11
        {
            get => _labelContent11;
            set
            {
                _labelContent11 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent12
        {
            get => _labelContent12;
            set
            {
                _labelContent12 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent13
        {
            get => _labelContent13;
            set
            {
                _labelContent13 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent14
        {
            get => _labelContent14;
            set
            {
                _labelContent14 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent15
        {
            get => _labelContent15;
            set
            {
                _labelContent15 = value;
                OnPropertyChanged();
            }
        }
        public string LabelContent16
        {
            get => _labelContent16;
            set
            {
                _labelContent16 = value;
                OnPropertyChanged();
            }
        }

        public string InfoLabel
        {
            get => _infoLabel;
            set
            {
                _infoLabel = value;
                OnPropertyChanged();
            }
        }
        public string FehlerLabel
        {
            get => _fehlerLabel;
            set
            {
                _fehlerLabel = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #endregion


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
