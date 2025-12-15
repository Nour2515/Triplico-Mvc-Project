using FinalEgyptExplorer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Configuration
{
    internal class TripPackageConfiguration : IEntityTypeConfiguration<TripPackage>
    {

        public void Configure(EntityTypeBuilder<TripPackage> builder)
        {
            builder.HasKey(tp => tp.Id);
            builder.Property(tp => tp.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(tp => tp.Description)
                   .HasColumnType("VARCHAR")
                   .HasMaxLength(1000);

            builder.Property(tp => tp.PriceperPerson)
                  .IsRequired();

            builder.Property(tp => tp.number_of_Days)
                  .IsRequired();

            builder.HasOne(tp => tp.Destination)
                   .WithMany(d => d.TripPackages)
                   .HasForeignKey(tp => tp.DestinationId);

            builder.HasMany(tp => tp.Activities)
                   .WithOne(a => a.TripPackages)
                   .HasForeignKey(a => a.TripPackageId);

            builder.HasMany(tp => tp.Bookings)
                   .WithOne(b => b.TripPackage)
                   .HasForeignKey(b => b.TripPackageId);

            builder.HasMany(tp => tp.TripReviews)
                   .WithOne(tr => tr.TripPackage)
                   .HasForeignKey(tr => tr.TripPackageId);


            builder.ToTable("TripPackages");

            builder.HasData(LoadTripPackages());

        }

        private List<TripPackage> LoadTripPackages()
        {
            return new List<TripPackage>
            {
                new TripPackage
                {
                    Id = 1,
                    Title = "Cairo Historical Adventure",
                    Description = "Explore the ancient wonders of Cairo including the Egyptian Museum, Cairo Tower, and Khan El Khalili bazaar.",
                    PriceperPerson = 2500,
                    number_of_Days = 3,
                    DestinationId = 1
                },
                new TripPackage
                {
                    Id = 2,
                    Title = "Giza Pyramids & Sphinx",
                    Description = "Visit the iconic Pyramids of Giza, Great Sphinx, and Saqqara Step Pyramid.",
                    PriceperPerson = 1800,
                    number_of_Days = 2,
                    DestinationId = 2
                },
                new TripPackage
                {
                    Id = 3,
                    Title = "Alexandria Heritage Tour",
                    Description = "Discover Alexandria's Greco-Roman history including Bibliotheca Alexandrina, Qaitbay Citadel, and Pompey's Pillar.",
                    PriceperPerson = 2300,
                    number_of_Days = 3,
                    DestinationId = 3
                },
                new TripPackage
                {
                    Id = 4,
                    Title = "Luxor Temple Discovery",
                    Description = "A cultural journey through Luxor’s famous temples and the Valley of the Kings.",
                    PriceperPerson = 3200,
                    number_of_Days = 4,
                    DestinationId = 4
                },
                new TripPackage
                {
                    Id = 5,
                    Title = "Aswan Nile Cruise",
                    Description = "Enjoy a luxury cruise along the Nile from Aswan to Kom Ombo, visiting Philae Temple and High Dam.",
                    PriceperPerson = 4000,
                    number_of_Days = 5,
                    DestinationId = 5
                },
                new TripPackage
                {
                    Id = 6,
                    Title = "Sharm El-Sheikh Diving Tour",
                    Description = "Experience world-class diving and snorkeling in the Red Sea with a relaxing resort stay.",
                    PriceperPerson = 3500,
                    number_of_Days = 4,
                    DestinationId = 6
                },
                new TripPackage
                {
                    Id = 7,
                    Title = "Hurghada Beach Escape",
                    Description = "Relax on the stunning beaches of Hurghada with optional water sports and desert safari.",
                    PriceperPerson = 2800,
                    number_of_Days = 4,
                    DestinationId = 7
                },
                new TripPackage
                {
                    Id = 8,
                    Title = "Fayoum Nature Escape",
                    Description = "A relaxing eco-trip exploring Wadi El Rayan waterfalls and Qarun Lake.",
                    PriceperPerson = 2000,
                    number_of_Days = 2,
                    DestinationId = 8
                },
                new TripPackage
                {
                    Id = 9,
                    Title = "Sinai Adventure Package",
                    Description = "Explore Mount Sinai, Saint Catherine’s Monastery, and the beautiful Colored Canyon.",
                    PriceperPerson = 3700,
                    number_of_Days = 4,
                    DestinationId = 9
                },
                new TripPackage
                {
                    Id = 10,
                    Title = "Marsa Alam Coral Reefs Tour",
                    Description = "Dive into the crystal-clear waters of Marsa Alam to explore colorful marine life and visit Wadi El Gemal National Park.",
                    PriceperPerson = 4600,
                    number_of_Days = 5,
                    DestinationId = 10
                },
                new TripPackage
                {
                    Id = 11,
                    Title = "Dahab Blue Hole Experience",
                    Description = "Experience Dahab’s laid-back vibes, camel rides, and Blue Hole diving adventure.",
                    PriceperPerson = 3700,
                    number_of_Days = 4,
                    DestinationId = 19
                },
                new TripPackage
                {
                    Id = 12,
                    Title = "Suez Historical Tour",
                    Description = "Visit Suez Canal House, Suez National Museum, and Ataqa Mountain.",
                    PriceperPerson = 1500,
                    number_of_Days = 2,
                    DestinationId = 11
                },
                new TripPackage
                {
                    Id = 13,
                    Title = "Ismailia Leisure Trip",
                    Description = "Relax by Temsah Lake and visit Ismailia Museum and De Lesseps House.",
                    PriceperPerson = 1800,
                    number_of_Days = 2,
                    DestinationId = 12
                }


            };
        }
    }
}