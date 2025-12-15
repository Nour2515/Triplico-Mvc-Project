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
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(u => u.F_Name)
                .HasColumnType("VARCHAR")
                   .HasMaxLength(50)
                    .IsRequired();


            builder.Property(u => u.L_Name)
               .HasColumnType("VARCHAR")
                  .HasMaxLength(50)
                   .IsRequired();


            builder.Property(u => u.Email)
               .HasColumnType("VARCHAR")
                  .HasMaxLength(100)
                   .IsRequired();


            builder.HasMany(u => u.Bookings)
                   .WithOne(b => b.User)
                   .HasForeignKey(b => b.UserId);

            builder.HasMany(u => u.TripReviews)
                  .WithOne(tr => tr.User)
                  .HasForeignKey(tr => tr.UserId);


            builder.ToTable("Users");

        }
    }
}
