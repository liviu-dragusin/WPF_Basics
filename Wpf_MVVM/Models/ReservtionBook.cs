using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf_MVVM.Exceptions;
using Wpf_MVVM.Services.ReservationConflictValidators;
using Wpf_MVVM.Services.ReservationCreators;
using Wpf_MVVM.Services.ReservationProviders;

namespace Wpf_MVVM.Models
{
    public class ReservationBook
    {
        public readonly IReservationProvider _reservationProvider;
        public readonly IReservationCreator _reservationCreator;
        public readonly IReservationConflictValidators _reservationConflictValidator;

        public ReservationBook(IReservationProvider reservationProvider, IReservationCreator reservationCreator, IReservationConflictValidators reservationConflictValidator)
        {
            _reservationProvider = reservationProvider;
            _reservationCreator = reservationCreator;
            _reservationConflictValidator = reservationConflictValidator;
        }

        //IEnumerable simplifica parcurgerea folosind foreach fara a expune detaliile implementarii
        public async Task<IEnumerable<Reservation>> GetAllReservation()
        {
            return await _reservationProvider.GetAllReservations();
        }

        public async 
        Task
        AddReservation(Reservation reservation)
        {
            Reservation conflictingReservation = await _reservationConflictValidator.GetConflictingReservation(reservation);

            if (conflictingReservation != null)
            {
                throw new ReservationConflictException(conflictingReservation, reservation);
            }

             await _reservationCreator.CreateReservation(reservation);

        }
    }
}
