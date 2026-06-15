using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using yp1.Models;

namespace yp1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Polzovateli> Polzovatelis { get; set; }
        public DbSet<Bronirovaniya> Bronirovaniyas { get; set; }
        public DbSet<Platezhi> Platezhis { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\defa41t;Database=bronirovaniyaDB;Trusted_Connection=True;");
        }


        

    }
}
