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
    internal class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(h => h.Name)
                  .IsRequired()
                  .HasMaxLength(150);

            builder.Property(h => h.Description)
                .HasColumnType("VARCHAR")
                   .HasMaxLength(500);

            builder.Property(h => h.rating)
                   .HasColumnType("decimal(2,1)");

            builder.HasOne(h => h.Destination)
                .WithMany(d => d.Hotels)
                .HasForeignKey(h => h.DestinationId);


            builder.ToTable("Hotels");

            builder.HasData(LoadHotels());
        }

        private List<Hotel> LoadHotels()
        {
            return new List<Hotel> {
           
    // ======= Cairo =======
    new Hotel { Id = 1, Name = "Marriott Mena House", Description = "5-star hotel overlooking the Pyramids of Giza.", rating = 5, DestinationId = 1 },
    new Hotel { Id = 2, Name = "Kempinski Nile Hotel", Description = "Luxury hotel in Garden City with Nile views.", rating = 5, DestinationId = 1 },
    new Hotel { Id = 3, Name = "Four Seasons Cairo Nile Plaza", Description = "Upscale hotel offering Nile views and fine dining.", rating = 5, DestinationId = 1 },
    new Hotel { Id = 4, Name = "Steigenberger El Tahrir", Description = "Modern hotel in downtown Cairo near Tahrir Square.", rating = 4, DestinationId = 1 },
    new Hotel { Id = 5, Name = "Conrad Cairo", Description = "Elegant riverside hotel with casino and restaurants.", rating = 5, DestinationId = 1 },
    new Hotel { Id = 6, Name = "Ramses Hilton", Description = "Iconic hotel overlooking the Nile River.", rating = 4, DestinationId = 1 },
    new Hotel { Id = 7, Name = "Sofitel Cairo Nile El Gezirah", Description = "Luxury hotel with infinity pool and Nile view.", rating = 5, DestinationId = 1 },
    new Hotel { Id = 8, Name = "Fairmont Nile City", Description = "Upscale hotel with rooftop pool and Nile view.", rating = 5, DestinationId = 1 },
    new Hotel { Id = 9, Name = "Cairo Marriott Hotel", Description = "Historic palace hotel in Zamalek.", rating = 5, DestinationId = 1 },
    new Hotel { Id = 10, Name = "The St. Regis Cairo", Description = "Ultra-luxury hotel with spa and premium dining.", rating = 5, DestinationId = 1 },

    // ======= Giza =======
    new Hotel { Id = 11, Name = "Le Méridien Pyramids Hotel & Spa", Description = "Hotel with views of the Great Pyramids.", rating = 5, DestinationId = 2 },
    new Hotel { Id = 12, Name = "Pyramids View Inn", Description = "Guesthouse directly facing the Pyramids.", rating = 4, DestinationId = 2 },
    new Hotel { Id = 13, Name = "Steigenberger Pyramids Cairo", Description = "Elegant hotel near Giza Plateau.", rating = 5, DestinationId = 2 },
    new Hotel { Id = 14, Name = "Guardian Guest House", Description = "Budget hotel with direct pyramid view.", rating = 3, DestinationId = 2 },
    new Hotel { Id = 15, Name = "Hayat Pyramids View Hotel", Description = "Affordable hotel with rooftop terrace.", rating = 4, DestinationId = 2 },
    new Hotel { Id = 16, Name = "Marriott Mena House", Description = "Historic hotel near the Pyramids.", rating = 5, DestinationId = 2 },
    new Hotel { Id = 17, Name = "Pyramids Planet Hotel", Description = "Cozy hotel with panoramic pyramid views.", rating = 3, DestinationId = 2 },
    new Hotel { Id = 18, Name = "Cairo Pyramids Hotel", Description = "Modern hotel close to the archaeological area.", rating = 4, DestinationId = 2 },
    new Hotel { Id = 19, Name = "Nine Pyramids View Hotel", Description = "Small hotel offering breakfast with view.", rating = 3, DestinationId = 2 },
    new Hotel { Id = 20, Name = "Golden Tulip Pyramids", Description = "Contemporary hotel with pool and dining.", rating = 4, DestinationId = 2 },

    // ======= Luxor =======
    new Hotel { Id = 21, Name = "Hilton Luxor Resort & Spa", Description = "5-star hotel on the Nile with spa.", rating = 5, DestinationId = 4 },
    new Hotel { Id = 22, Name = "Steigenberger Nile Palace", Description = "Luxurious hotel with Nile views.", rating = 5, DestinationId = 4 },
    new Hotel { Id = 23, Name = "Sofitel Winter Palace Luxor", Description = "Historic Victorian palace hotel.", rating = 5, DestinationId = 4 },
    new Hotel { Id = 24, Name = "Nile Valley Hotel", Description = "Mid-range hotel on the West Bank.", rating = 4, DestinationId = 4 },
    new Hotel { Id = 25, Name = "Aracan Eatabe Luxor Hotel", Description = "Family-friendly hotel near the Nile.", rating = 4, DestinationId = 4 },
    new Hotel { Id = 26, Name = "Sonesta St. George Hotel", Description = "Elegant hotel with Nile views.", rating = 5, DestinationId = 4 },
    new Hotel { Id = 27, Name = "Pyramisa Isis Hotel", Description = "Large hotel with multiple pools.", rating = 4, DestinationId = 4 },
    new Hotel { Id = 28, Name = "Nefertiti Hotel", Description = "Small hotel overlooking Luxor Temple.", rating = 3, DestinationId = 4 },
    new Hotel { Id = 29, Name = "Amon Hotel", Description = "Charming garden-style hotel.", rating = 3, DestinationId = 4 },
    new Hotel { Id = 30, Name = "Hotel Sheherazade", Description = "Boutique hotel with tranquil setting.", rating = 4, DestinationId = 4 },

    // ======= Aswan =======
    new Hotel { Id = 31, Name = "Sofitel Legend Old Cataract", Description = "Iconic 5-star hotel on the Nile.", rating = 5, DestinationId = 5 },
    new Hotel { Id = 32, Name = "Mövenpick Resort Aswan", Description = "Island hotel with panoramic views.", rating = 5, DestinationId = 5 },
    new Hotel { Id = 33, Name = "Pyramisa Isis Island Aswan", Description = "Hotel on an island in the Nile.", rating = 4, DestinationId = 5 },
    new Hotel { Id = 34, Name = "Basma Hotel Aswan", Description = "Hotel near Nubian Museum.", rating = 4, DestinationId = 5 },
    new Hotel { Id = 35, Name = "Citymax Hotel Aswan", Description = "Modern mid-range option in city center.", rating = 4, DestinationId = 5 },
    new Hotel { Id = 36, Name = "Nubian Dream", Description = "Traditional Nubian-style guesthouse.", rating = 3, DestinationId =5 },
    new Hotel { Id = 37, Name = "Anakato Nubian Houses", Description = "Colorful houses by the Nile.", rating = 4, DestinationId = 5 },
    new Hotel { Id = 38, Name = "Obelisk Nile Hotel", Description = "Comfortable hotel with pool.", rating = 3, DestinationId = 5 },
    new Hotel { Id = 39, Name = "Tolip Aswan Hotel", Description = "Nile-side hotel with large balconies.", rating = 4, DestinationId = 5 },
    new Hotel { Id = 40, Name = "Nubian Holiday House Aswan", Description = "Guesthouse in Nubian village.", rating = 3, DestinationId = 5 },

    // ======= Alexandria =======
    new Hotel { Id = 41, Name = "Four Seasons Hotel Alexandria", Description = "Luxury hotel at San Stefano.", rating = 5, DestinationId = 3 },
    new Hotel { Id = 42, Name = "Hilton Alexandria Corniche", Description = "Upscale seafront hotel.", rating = 5, DestinationId = 3 },
    new Hotel { Id = 43, Name = "Sheraton Montazah Hotel", Description = "Hotel overlooking the Mediterranean.", rating = 4, DestinationId = 3 },
    new Hotel { Id = 44, Name = "Steigenberger Cecil Hotel", Description = "Historic hotel in downtown Alexandria.", rating = 4, DestinationId = 3 },
    new Hotel { Id = 45, Name = "Paradise Inn Le Metropole", Description = "Boutique heritage hotel.", rating = 4, DestinationId = 3 },
    new Hotel { Id = 46, Name = "Windsor Palace Hotel", Description = "Elegant seafront accommodation.", rating = 4, DestinationId = 3 },
    new Hotel { Id = 47, Name = "Romance Alexandria Corniche", Description = "Seaview rooms near Stanley Bridge.", rating = 4, DestinationId = 3 },
    new Hotel { Id = 48, Name = "Plaza Hotel Alexandria", Description = "Classic hotel near Sidi Gaber.", rating = 4, DestinationId = 3 },
    new Hotel { Id = 49, Name = "Cherry Maryski Hotel", Description = "Modern mid-range hotel.", rating = 3, DestinationId = 3 },
    new Hotel { Id = 50, Name = "Downtown Hotel Alexandria", Description = "Simple hotel in city center.", rating = 3, DestinationId = 3 },

     // ======= Marsa Matrouh =======
    new Hotel { Id = 51, Name = "Mirabel Beach Resort", Description = "Elegant beachfront resort offering Red Sea views.", rating = 5, DestinationId = 24 },
    new Hotel { Id = 52, Name = "Jaz Marina Resort & Spa", Description = "Luxury resort featuring private beach and wellness spa.", rating = 5, DestinationId = 24 },
    new Hotel { Id = 53, Name = "Cleopatra Valley Resort", Description = "Family-friendly resort inspired by ancient Egyptian design.", rating = 4, DestinationId = 24 },
    new Hotel { Id = 54, Name = "Riviera Beach Resort", Description = "Relaxed resort with beachfront dining and pools.", rating = 4, DestinationId = 24 },
    new Hotel { Id = 55, Name = "Ahlan Beach Resort", Description = "Cozy resort ideal for families near the beach.", rating = 4, DestinationId = 24 },
    new Hotel { Id = 56, Name = "Mena House Matrouh", Description = "Boutique hotel offering sea view suites.", rating = 4, DestinationId = 24 },
    new Hotel { Id = 57, Name = "Marriott Palm Island Resort", Description = "Upscale island resort with private beach.", rating = 5, DestinationId = 24 },
    new Hotel { Id = 58, Name = "Hayat Beach Resort", Description = "Beach resort with family entertainment.", rating = 4, DestinationId = 24 },
    new Hotel { Id = 59, Name = "Astra Beach Resort", Description = "Modern resort near popular attractions.", rating = 4, DestinationId = 24 },
    new Hotel { Id = 60, Name = "Amwaj Beach Resort", Description = "Beachfront property with leisure activities.", rating = 4, DestinationId = 24 },

    // ======= Hurghada =======
    new Hotel { Id = 61, Name = "The Oberoi Beach Resort", Description = "Luxury resort with private villas and pristine beaches.", rating = 5, DestinationId = 7 },
    new Hotel { Id = 62, Name = "Four Seasons Resort Hurghada", Description = "Five-star resort with stunning Red Sea views.", rating = 5, DestinationId = 7 },
    new Hotel { Id = 63, Name = "Centro Courtyard by Marriott", Description = "Modern hotel with comfortable rooms and great service.", rating = 4, DestinationId = 7 },
    new Hotel { Id = 64, Name = "Jaz Aquaviva", Description = "All-inclusive resort with huge waterpark.", rating = 5, DestinationId = 7 },
    new Hotel { Id = 65, Name = "Hyatt Regency Hurghada", Description = "Premium resort with multiple pools and fine dining.", rating = 5, DestinationId = 7 },
    new Hotel { Id = 66, Name = "Sheraton Hurghada Resort", Description = "Iconic hotel on the Red Sea coast.", rating = 4, DestinationId = 7 },
    new Hotel { Id = 67, Name = "Daw Beach Resort", Description = "Charming resort with family-friendly atmosphere.", rating = 4, DestinationId = 7 },
    new Hotel { Id = 68, Name = "Astra El Gouna Resort", Description = "Relaxing stay in the heart of El Gouna.", rating = 4, DestinationId = 7 },
    new Hotel { Id = 69, Name = "Discovery Resort", Description = "Seaside resort offering diving and snorkeling activities.", rating = 4, DestinationId = 7 },
    new Hotel { Id = 70, Name = "Magic Life Resort", Description = "Lively resort with entertainment and dining options.", rating = 4, DestinationId = 7 },

    // ======= Sharm El Sheikh =======
    new Hotel { Id = 71, Name = "Four Seasons Resort Sharm El Sheikh", Description = "Luxury resort on the Red Sea with private beach and spa.", rating = 5, DestinationId = 6 },
    new Hotel { Id = 72, Name = "Savoy Sharm El Sheikh", Description = "Upscale resort with multiple restaurants and pools.", rating = 5, DestinationId = 6 },
    new Hotel { Id = 73, Name = "Fayrouz Resort Beach Resort by Marriott", Description = "Beachfront resort near Naama Bay.", rating = 5, DestinationId = 6 },
    new Hotel { Id = 74, Name = "Hyatt Regency Sharm El Sheikh", Description = "Five-star resort with scenic Red Sea views.", rating = 5, DestinationId = 6 },
    new Hotel { Id = 75, Name = "Xterior Dolphin Hotel", Description = "Comfortable hotel close to beaches and diving spots.", rating = 4, DestinationId = 6 },
    new Hotel { Id = 76, Name = "Paradise Resort & Spa - Blue Diving", Description = "Resort famous for diving and relaxation.", rating = 4, DestinationId = 6 },
    new Hotel { Id = 77, Name = "IL Mercato Hotel & Spa", Description = "Stylish hotel with rooftop pool and spa.", rating = 4, DestinationId = 6 },
    new Hotel { Id = 78, Name = "Stella Di Mare Beach Hotel & Spa", Description = "Elegant resort offering sea views and fine dining.", rating = 5, DestinationId = 6},
    new Hotel { Id = 79, Name = "Seagull All-Inclusive Beach Resort", Description = "Family-friendly all-inclusive resort on the Red Sea.", rating = 4, DestinationId = 6 },
    new Hotel { Id = 80, Name = "Royal Seasons Hotel", Description = "Modern hotel with excellent amenities and comfort.", rating = 4, DestinationId = 6 }

        };
        }
        
    }
}
