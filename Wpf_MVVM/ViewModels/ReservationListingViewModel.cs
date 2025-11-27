using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Wpf_MVVM.Commands;
using Wpf_MVVM.Models;
using Wpf_MVVM.Services;
using Wpf_MVVM.Stores;

namespace Wpf_MVVM.ViewModels
{
    public class ReservationListingViewModel : ViewModelBase
    {
        private readonly HotelStore _hotelStore;
        private readonly ObservableCollection<ReservationViewModel> _reservations;

        public IEnumerable<ReservationViewModel> Reservations => _reservations;

        public ICommand LoadReservationsCommand { get; }
        public ICommand MakeReservationCommand { get; }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        public ReservationListingViewModel(HotelStore hotelStore, NavigationService navigationService)
        {
            _hotelStore = hotelStore;
            _reservations = new ObservableCollection<ReservationViewModel>();

            // Listen for when the reservations in the store change
            _hotelStore.ReservationsChanged += OnReservationsChanged;

            // Commands
            MakeReservationCommand = new NavigateCommand(navigationService, typeof(MakeReservationViewModel));
            LoadReservationsCommand = new LoadReservationsCommand(this, hotelStore);
        }

        public static ReservationListingViewModel LoadViewModel(HotelStore hotelStore, NavigationService navigationService)
        {
            ReservationListingViewModel viewModel = new ReservationListingViewModel(hotelStore, navigationService);
            viewModel.LoadReservationsCommand.Execute(null);
            return viewModel;
        }

        public void UpdateReservations(IEnumerable<Reservation> reservations)
        {
            _reservations.Clear();
            foreach (Reservation reservation in reservations)
            {
                // This assumes you have a ReservationViewModel class.
                // If not, you'll need to create it.
                ReservationViewModel reservationViewModel = new ReservationViewModel(reservation);
                _reservations.Add(reservationViewModel);
            }
        }

        // When the hotel store's reservation list changes, update this view model's list
        private void OnReservationsChanged()
        {
            UpdateReservations(_hotelStore.Reservations);
        }

    }
}