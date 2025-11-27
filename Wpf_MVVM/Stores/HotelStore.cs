using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Wpf_MVVM.Models;

namespace Wpf_MVVM.Stores
{
    public class HotelStore
    {
        private readonly Hotel _hotel;
        private readonly List<Reservation> _reservations;
        private readonly Lazy<Task> _initializeLazy;

        public IEnumerable<Reservation> Reservations => _reservations;

        // Event that ViewModels can subscribe to
        public event Action? ReservationsChanged;

        public HotelStore(Hotel hotel)
        {
            _hotel = hotel;
            _reservations = new List<Reservation>();
            _initializeLazy = new Lazy<Task>(Initialize);
        }

        public async Task Load()
        {
            await _initializeLazy.Value;
        }

        public async Task MakeReservation(Reservation reservation)
        {
            await _hotel.MakeReservation(reservation); // This saves to the DB

            // Add to the local list and notify subscribers
            _reservations.Add(reservation);
            ReservationsChanged?.Invoke();
        }

        private async Task Initialize()
        {
            IEnumerable<Reservation> reservations = await _hotel.GetAllReservations();
            _reservations.Clear();
            _reservations.AddRange(reservations);
        }
    }
}