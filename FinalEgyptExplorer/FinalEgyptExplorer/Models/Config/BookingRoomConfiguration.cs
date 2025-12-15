using FinalEgyptExplorer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalEgyptExplorer.Configuration
{
    internal class BookingRoomConfiguration : IEntityTypeConfiguration<BookingRoom>
    {
        public void Configure(EntityTypeBuilder<BookingRoom> builder)
        {
            // Primary Key
            builder.HasKey(br => br.Id);

            builder.Property(e => e.RoomId)
             .HasColumnName("RoomId");
            // Booking relationship
            builder.HasOne(br => br.Booking)
                   .WithMany(b => b.BookingRooms)
                   .HasForeignKey(br => br.BookingId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Room relationship
            builder.HasOne(br => br.Room)
                   .WithMany(r => r.BookingRooms)
                   .HasForeignKey(br => br.RoomId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("BookingRooms");
        }
    }
}
