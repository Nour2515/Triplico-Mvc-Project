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
    internal class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount)
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

            builder.Property(p => p.PaymentMethod)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(p => p.Status)
                   .HasMaxLength(30)
                   .HasDefaultValue("Pending");

            builder.Property(p => p.PaymentDate)
       .IsRequired();

            builder.Property(p => p.CardHolderName)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(p => p.CardNumber)
                   .HasMaxLength(16)
                   .IsRequired(false);

            builder.Property(p => p.ExpiryDate)
                   .HasMaxLength(5)
                   .IsRequired(false);

            builder.Property(p => p.CVV)
                   .HasMaxLength(4)
                   .IsRequired(false);




            builder.HasOne(p => p.Booking)
                   .WithOne(b => b.Payment)
                   .HasForeignKey<Payment>(p => p.BookingId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("Payments");
        }
    }
}
