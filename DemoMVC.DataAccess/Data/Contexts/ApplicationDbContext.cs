using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DemoMVC.DataAccess.Models;
using System.Reflection;

namespace DemoMVC.DataAccess.Data.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Depeartment> Depeartments { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    #region Why We Do not Use Base OnConfiguring
        //    //base.OnConfiguring(optionsBuilder); 
        //    // Not needed unless you have a specific reason to call the base implementation
        //    #endregion

        //    optionsBuilder.UseSqlServer("ConnectionString"); // Not a good practice to hardcode connection string
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
