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
    internal class ReviewsConfiguration : IEntityTypeConfiguration<TripReview>
    {
        public void Configure(EntityTypeBuilder<TripReview> builder)
        {
            builder.HasKey(r => new { r.UserId, r.TripPackageId });

            builder.Property(r => r.Rating)
                   .IsRequired();

            builder.Property(r => r.Comment)
                   .HasMaxLength(500);

            builder.HasOne(r => r.User)
                   .WithMany(u => u.TripReviews)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.TripPackage)
                   .WithMany(tp => tp.TripReviews)
                   .HasForeignKey(r => r.TripPackageId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("Reviews");
        }
    }
}
