using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpf_MVVM.DbContexts
{
    public class ReservommDesignTimeDbContextFactory : IDesignTimeDbContextFactory<ReservoomDbContext>
    {
        public ReservoomDbContext CreateDbContext(string[] args)
        {
            DbContextOptions options= new DbContextOptionsBuilder().UseSqlite("Data Source=reservoom.db").Options;
            return new ReservoomDbContext(options);
        }
    }
}
