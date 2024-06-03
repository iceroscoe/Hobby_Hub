using System;
using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;
using System.Runtime.CompilerServices;
using System.Text;

namespace Hobby_Hub.Models
{
    public class Interest : INotifyPropertyChanged
    {
        public int InterestId { get; set; }
        public string InterestName { get; set; }

        public Interest(int id, string name)
        {
            InterestId = id;
            InterestName = name;
        }

        #region viewsAtributes
        private bool _isVisible = true;
        public bool IsVisible
        {
            get { return _isVisible; }
            set
            {
                if (_isVisible != value)
                {
                    _isVisible = value;
                    OnPropertyChanged(nameof(IsVisible));
                }
            }
        }

        private Color _containerBackgroundColor = Color.White;
        public Color ContainerBackgroundColor
        {
            get => _containerBackgroundColor;
            set
            {
                if (_containerBackgroundColor != value)
                {
                    _containerBackgroundColor = value;
                    OnPropertyChanged(nameof(ContainerBackgroundColor));
                }
            }
        }
        private Color _containerTextColor = Color.Black;
        public Color ContainerTextColor
        {
            get => _containerTextColor;
            set
            {
                if (_containerTextColor != value)
                {
                    _containerTextColor = value;
                    OnPropertyChanged(nameof(ContainerTextColor));
                }
            }
        }
        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "", Action onChanged = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            onChanged?.Invoke();
            OnPropertyChanged(propertyName);
            return true;
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            var changed = PropertyChanged;
            if (changed == null)
                return;

            changed.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
        #endregion
    }
}
