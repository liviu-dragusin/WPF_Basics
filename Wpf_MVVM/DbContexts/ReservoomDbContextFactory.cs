using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpf_MVVM.DbContexts
{
    public class ReservoomDbContextFactory
    {
        public readonly string _connectionString;
        public ReservoomDbContextFactory(string connectionString)
        {
            _connectionString = connectionString;
        }
        public ReservoomDbContext CreateDbContext()
        {
            DbContextOptions options = new DbContextOptionsBuilder().UseSqlite(_connectionString).Options;
            return new ReservoomDbContext(options);
        }
    }
}
