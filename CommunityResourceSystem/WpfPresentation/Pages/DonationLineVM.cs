using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using DataDomain;

namespace WpfPresentation.Pages
{
    public class DonationLineVM : INotifyPropertyChanged
    {
        private bool _isSelected;
        private int _checkInQuantity;

        public int DonationLineID { get; set; }
        public string DonationID { get; set; }
        public string ItemID { get; set; }
        public string LineDescription { get; set; }
        public int ItemQuantity { get; set; }
        public bool Perishable { get; set; }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged();
                if (value && _checkInQuantity == 0)
                    _checkInQuantity = ItemQuantity;
                OnPropertyChanged(nameof(CheckInQuantity));
            }
        }

        public int CheckInQuantity
        {
            get => _checkInQuantity;
            set
            {
                _checkInQuantity = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}