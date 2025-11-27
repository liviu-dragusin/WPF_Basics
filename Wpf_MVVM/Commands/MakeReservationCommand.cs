using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using Wpf_MVVM.Exceptions;
using Wpf_MVVM.Models;
using Wpf_MVVM.Services;
using Wpf_MVVM.Stores;
using Wpf_MVVM.ViewModels;

namespace Wpf_MVVM.Commands
{
    public class MakeReservationCommand : AsyncCommandBase
    {
        private readonly MakeReservationViewModel _makeReservationViewModel;
        private readonly HotelStore _hotelStore;
        private readonly NavigationService _reservationViewNavigationService;

        public MakeReservationCommand(MakeReservationViewModel makeReservationViewModel,
                                      HotelStore hotelStore,
                                      NavigationService reservationViewNavigationService)
        {
            _makeReservationViewModel = makeReservationViewModel;
            _hotelStore = hotelStore;
            _reservationViewNavigationService = reservationViewNavigationService;

            _makeReservationViewModel.PropertyChanged += OnViewModelPropertyChanged;
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MakeReservationViewModel.Username) ||
                e.PropertyName == nameof(MakeReservationViewModel.FloorNumber) ||
                e.PropertyName == nameof(MakeReservationViewModel.RoomNumber))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter) // Modificat: object?
        {
            return !string.IsNullOrEmpty(_makeReservationViewModel.Username) &&
                   _makeReservationViewModel.RoomNumber > 0 &&
                   _makeReservationViewModel.FloorNumber > 0 &&
                   base.CanExecute(parameter);
        }

        public override async Task ExecuteAsync(object? parameter) // Modificat: object?
        {
            Reservation reservation = new Reservation(
                new RoomID(_makeReservationViewModel.RoomNumber, _makeReservationViewModel.FloorNumber),
                _makeReservationViewModel.Username,
                _makeReservationViewModel.StartDate,
                _makeReservationViewModel.EndDate
            );

            try
            {
                await _hotelStore.MakeReservation(reservation);

                MessageBox.Show("Successfully reserved room.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Navighează înapoi la lista de rezervări
                _reservationViewNavigationService.Navigate(typeof(ReservationListingViewModel));
            }
            catch (ReservationConflictException)
            {
                MessageBox.Show("This room is already taken.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to make reservation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}