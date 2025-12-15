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
    internal class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
        builder.HasKey(r => r.Id);

            builder.Property(r => r.Room_Type)
                   .IsRequired()
                   .HasMaxLength(100);

        builder.Property(r => r.Price_per_Night)
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

        builder.Property(r => r.Capacity)
                   .IsRequired();

        builder.Property(r => r.Availability)
                   .HasDefaultValue(true);

            builder.HasOne(r => r.Hotel)
                       .WithMany(h => h.Rooms)
                       .HasForeignKey(r => r.HotelId);

            builder.HasMany(r => r.BookingRooms)
              .WithOne(br => br.Room)
              .HasForeignKey(br => br.RoomId);


            builder.ToTable("Rooms");

            builder.HasData(RoomSeedData.LoadRooms());
        }
}
}