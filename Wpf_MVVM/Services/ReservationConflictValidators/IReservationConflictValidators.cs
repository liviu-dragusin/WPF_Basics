using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf_MVVM.Models;

namespace Wpf_MVVM.Services.ReservationConflictValidators
{
    public interface IReservationConflictValidators
    {
        Task<Reservation> GetConflictingReservation(Reservation reservation);
    }
}
