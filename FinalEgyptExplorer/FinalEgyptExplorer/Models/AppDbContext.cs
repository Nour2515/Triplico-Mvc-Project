using FinalEgyptExplorer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FinalEgyptExplorer
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<LandMark> LandMarks { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<TripReview> Reviews { get; set; }
        public DbSet<TripPackage> TripPackages { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Activity> Activities { get; set; }
       public DbSet<BookingRoom> BookingRooms { get; set; }



        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            var config = new ConfigurationBuilder()
               .AddJsonFile("db1.json")
               .Build();

            var connectionString = config.GetSection("constr").Value;
            //.UseLazyLoadingProxies() 
            optionsBuilder
                .UseSqlServer(connectionString)
               .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
               ;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

    }
}
