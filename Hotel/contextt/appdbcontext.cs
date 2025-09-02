using Hotel.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.contextt
{
    public class appdbcontext : DbContext
    {



        public DbSet<users> Users { get; set; }
        public DbSet<Rooms> roomss { get; set; }
        public DbSet<Reservationss> reservationsses { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
