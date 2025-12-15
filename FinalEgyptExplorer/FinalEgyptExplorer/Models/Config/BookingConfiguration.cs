using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Configuration
{
    internal class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {

            builder.HasKey(b => b.Id);

            builder.Property(b => b.CheckInDate)
                   .IsRequired();

            builder.Property(b => b.CheckOutDate)
                   .IsRequired();

            builder.Property(b => b.TotalPrice)
                   .HasColumnType("decimal(10,2)")  
                   .IsRequired();

            builder.Property(b => b.NumberOfPersons)
                   .HasDefaultValue(1);

            builder.Property(b => b.Status)
                   .HasMaxLength(50)
                   .HasConversion<string>();

            builder.HasOne(b => b.User)
                   .WithMany(u => u.Bookings)
                   .HasForeignKey(b => b.UserId);

            builder.HasOne(b => b.TripPackage)
                   .WithMany(tp => tp.Bookings)
                   .HasForeignKey(b => b.TripPackageId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.BookingRooms)
                .WithOne(br => br.Booking)
                .HasForeignKey(br => br.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Payment)
                   .WithOne(p => p.Booking)
                   .HasForeignKey<Payment>(p => p.BookingId);

            builder.ToTable("Bookings");


        }
    }
}
