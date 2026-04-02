using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IsomorphicSpanningTree.ViewModels
{
    /// <summary>
    /// Модель строки ввода ребра с автоматической валидацией.
    /// </summary>
    public class EdgeInput : INotifyPropertyChanged
    {
        private int _u = -1;
        private int _v = -1;
        private bool _isValid;

        public int U
        {
            get => _u;
            set
            {
                if (SetField(ref _u, value))
                    Validate();
            }
        }

        public int V
        {
            get => _v;
            set
            {
                if (SetField(ref _v, value))
                    Validate();
            }
        }

        public bool IsValid
        {
            get => _isValid;
            private set => SetField(ref _isValid, value);
        }

        private void Validate()
        {
            IsValid = U >= 0 && V >= 0 && U != V;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}