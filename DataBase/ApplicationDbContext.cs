using Microsoft.EntityFrameworkCore;
using OnlineBookingAPI.Models.Enteties;
using System.Collections.Generic;

namespace OnlineBookingAPI.DataBase
{
    public class ApplicationDbContextParak : DbContext
    {
        public ApplicationDbContextParak(DbContextOptions<ApplicationDbContextParak> options) 
            : base(options)
        {
            
        }

        public DbSet<Employee> employees { get; set; }

        //public DbSet<Person> persons { get; set; }

    }
}


