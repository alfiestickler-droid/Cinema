using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class CinemaDbContext : DbContext
    {
        private readonly string _connectionString;

        public CinemaDbContext(string connectionString = "Data Source=Cinema.db")
        {
            _connectionString = connectionString;
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<CinemaScreen> Screens {  get; set; }
        public DbSet<Screening> Screenings { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(_connectionString);
        }
    }
}
