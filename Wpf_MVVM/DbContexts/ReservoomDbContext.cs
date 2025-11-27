using Microsoft.EntityFrameworkCore;
using Wpf_MVVM.DTOs;
using Wpf_MVVM.Models;

namespace Wpf_MVVM.DbContexts
{
    public class ReservoomDbContext : DbContext
    {
        public ReservoomDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<ReservationDTO> Reservations { get; set; }

    }
}
