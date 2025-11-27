using System;
using System.Windows.Input;
using Wpf_MVVM.Commands;
using Wpf_MVVM.Models;
using Wpf_MVVM.Services;
using Wpf_MVVM.Stores;

namespace Wpf_MVVM.ViewModels
{
    public class MakeReservationViewModel : ViewModelBase
    {
        private string _username = string.Empty;
        public string Username
        {
            get { return _username; }
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        private int _floorNumber = 1;
        public int FloorNumber
        {
            get { return _floorNumber; }
            set
            {
                _floorNumber = value;
                OnPropertyChanged(nameof(FloorNumber));
            }
        }

        private int _roomNumber;
        public int RoomNumber
        {
            get { return _roomNumber; }
            set
            {
                _roomNumber = value;
                OnPropertyChanged(nameof(RoomNumber));
            }
        }

        private DateTime _startDate = DateTime.Now;
        public DateTime StartDate
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                OnPropertyChanged(nameof(StartDate));
            }
        }

        private DateTime _endDate = DateTime.Now.AddDays(1);
        public DateTime EndDate
        {
            get { return _endDate; }
            set
            {
                _endDate = value; // Corecție bug
                OnPropertyChanged(nameof(EndDate));
            }
        }

        public ICommand SubmitCommand { get; }
        public ICommand CancelCommand { get; }

        public MakeReservationViewModel(HotelStore hotelStore, NavigationService navigationService)
        {
            SubmitCommand = new MakeReservationCommand(this, hotelStore, navigationService);
            CancelCommand = new NavigateCommand(navigationService, typeof(ReservationListingViewModel));
        }
    }
}