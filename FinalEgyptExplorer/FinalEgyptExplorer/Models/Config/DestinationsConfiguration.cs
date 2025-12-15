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
    internal class DestinationsConfiguration : IEntityTypeConfiguration<Destination>
    {
        public void Configure(EntityTypeBuilder<Destination> builder)
        {
            builder.HasKey(d => d.Id);


            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.HasMany(d => d.LandMarks)
                   .WithOne(l => l.Destination)
                   .HasForeignKey(l => l.DestinationId);

            builder.HasMany(d => d.Hotels)
                   .WithOne(h => h.Destination)
                   .HasForeignKey(h => h.DestinationId);

            builder.HasMany(d => d.Hotels)
                   .WithOne(h => h.Destination)
                   .HasForeignKey(h => h.DestinationId);
          

            builder.ToTable("Destinations");

            builder.HasData(LoadDestinations());
        }

        private List<Destination> LoadDestinations()
        {
            return new List<Destination>
    {
        new Destination {
            Id = 1, Name = "Cairo",
            Description = "Cairo, Egypt’s bustling capital, is a vibrant city where ancient history meets modern life. It sits along the Nile River and is home to iconic landmarks like the Great Pyramids of Giza, the Sphinx, and the Egyptian Museum. The city buzzes with energy, from the lively markets of Khan El Khalili to the quiet beauty of Al-Azhar Park. Cairo offers an extraordinary mix of pharaonic treasures, Islamic architecture, and contemporary culture, making it a true window into Egypt’s timeless spirit and modern heartbeat.",
            Image="~/Images/Destinations/CairoCity.jpeg"
        },
        new Destination {
            Id = 2, Name = "Giza",
            Description = "Giza, on the Nile’s west bank, is synonymous with Egypt’s most famous monuments—the Pyramids and the Sphinx. This ancient necropolis embodies the greatness of Egypt’s Old Kingdom and stands as a symbol of humanity’s engineering genius. Visitors can explore the Solar Boat Museum, watch a sound and light show, or enjoy panoramic desert views. Beyond history, Giza also boasts vibrant local neighborhoods, cafes, and a modern connection to Cairo. It’s the place where myth, mystery, and civilization meet under the Egyptian sun."
            ,Image="~/Images/Destinations/pyramid-giza.jpg"
        },
        new Destination {
            Id = 3, Name = "Alexandria",
            Description = "Alexandria, Egypt’s Mediterranean gem, blends sea breeze with history. Founded by Alexander the Great, it was once home to the Great Library and Lighthouse, wonders of the ancient world. Today, visitors explore the Bibliotheca Alexandrina, Qaitbay Citadel, and Montaza Palace Gardens. The corniche stretches for miles along the sea, dotted with seafood restaurants and cafes. Alexandria’s charm lies in its fusion of Greek, Roman, and Egyptian influences, offering travelers a poetic journey through history, culture, and coastal serenity."
            ,Image="~/Images/Destinations/AlexandriaCity.jpeg"
        },
        new Destination {
            Id = 4, Name = "Luxor",
            Description = "Luxor, known as the world’s greatest open-air museum, stands on the ruins of ancient Thebes. It’s home to the grand temples of Karnak and Luxor, and across the Nile lies the Valley of the Kings, where pharaohs like Tutankhamun were laid to rest. Visitors can take hot-air balloon rides, Nile cruises, and explore colossal statues and hieroglyph-covered tombs. Luxor embodies the glory of Egypt’s golden age and offers a deeply spiritual atmosphere, blending history, beauty, and mystery in one magnificent destination."
            ,Image="~/Images/Destinations/LuxorCity.jpeg"
        },
        new Destination {
            Id = 5, Name = "Aswan",
            Description = "Aswan, in southern Egypt, is a tranquil city along the Nile, known for its Nubian culture and scenic beauty. Landmarks include Philae Temple, dedicated to the goddess Isis, the Unfinished Obelisk, and the majestic High Dam. Visitors can enjoy felucca rides at sunset, explore Elephantine Island, or visit colorful Nubian villages. Aswan’s relaxed pace and warm hospitality make it a peaceful retreat. With its golden desert landscapes and vibrant traditions, Aswan offers an authentic experience of Egypt’s timeless charm."
            ,Image="~/Images/Destinations/Aswan.jpeg"
        },
        new Destination {
            Id = 6, Name = "Sharm El Sheikh",
            Description = "Sharm El Sheikh, on the southern tip of the Sinai Peninsula, is a paradise of turquoise waters and coral reefs. It’s a world-renowned diving and snorkeling destination, featuring Ras Mohammed National Park and the Straits of Tiran. The resort city also offers luxury hotels, nightlife, and desert adventures like quad biking and camel safaris. Visitors can climb Mount Sinai or explore Bedouin culture under starlit skies. Sharm perfectly balances relaxation, adventure, and natural wonder, making it a jewel of the Red Sea."
            ,Image="~/Images/Destinations/Sharm.jpeg"
        },
        new Destination {
            Id = 7, Name = "Hurghada",
            Description = "Hurghada, once a small fishing village, has become one of Egypt’s most popular Red Sea resorts. Stretching along crystal-clear waters, it offers endless opportunities for snorkeling, diving, and kitesurfing. The city’s Marina Boulevard and vibrant bazaars attract travelers from around the world. Beyond the beaches, visitors can explore desert safaris and Bedouin camps. With its blend of sun, sand, and sea, Hurghada is the perfect escape for relaxation and fun, offering a laid-back yet lively coastal experience."
            ,Image="~/Images/Destinations/Hurghada.jpeg"
        },
        new Destination {
            Id = 8, Name = "Fayoum",
            Description = "Fayoum, Egypt’s hidden oasis, is a landscape of lakes, waterfalls, and ancient wonders. Only a short drive from Cairo, it’s home to Wadi El Rayan and Wadi Al-Hitan, a UNESCO site known for prehistoric whale fossils. Visitors can enjoy birdwatching, desert safaris, and pottery villages like Tunis. Fayoum’s mix of nature, history, and tranquility makes it an eco-friendly paradise. It’s where the desert meets water, offering a refreshing and authentic Egyptian experience away from the crowds."
            ,Image="~/Images/Destinations/Fayoum.jpeg"
        },
        new Destination {
            Id = 9, Name = "Sinai",
            Description = "The Sinai Peninsula bridges Africa and Asia, combining sacred heritage with breathtaking nature. It’s home to Mount Sinai and St. Catherine’s Monastery, two of the world’s oldest spiritual landmarks. Beyond its religious importance, Sinai offers dramatic mountains, pristine beaches, and coral-filled seas. Visitors can hike trails, dive in the Gulf of Aqaba, or camp under starry skies. Its raw beauty and spiritual aura make Sinai one of Egypt’s most magical and diverse destinations for adventure and reflection."
            ,Image="~/Images/Destinations/sinai.jpeg"
        },
        new Destination {
            Id = 10, Name = "Marsa Alam",
            Description = "Marsa Alam, on Egypt’s southern Red Sea coast, is a paradise for divers and nature lovers. Its untouched reefs, turquoise lagoons, and golden beaches attract those seeking peace and adventure. The region is famous for dolphin encounters at Sataya Reef and the stunning Elphinstone Reef. Luxury resorts blend seamlessly with desert scenery, offering serenity and comfort. Whether exploring coral gardens or desert mountains, Marsa Alam provides an exclusive, tranquil escape from the ordinary."
            ,Image="~/Images/Destinations/MarsaAlam.jpeg"
        },
        new Destination {
            Id = 11, Name = "Suez",
            Description = "Suez, located at the southern entrance of the Suez Canal, connects the Mediterranean to the Red Sea. It’s a city of strategic importance and maritime heritage. Visitors can watch massive ships pass through the canal, visit the Suez National Museum, or relax by the Gulf of Suez. The city played a key role in modern Egyptian history and remains a hub of commerce and culture. Suez combines industrial energy with coastal beauty, symbolizing Egypt’s gateway between continents and seas."
            ,Image="~/Images/Destinations/Suez.jpeg"
        },
        new Destination {
            Id = 19, Name = "Dahab",
            Description = "Dahab, meaning ‘gold’ in Arabic, is a laid-back beach town on the Sinai Peninsula. It’s famous for its diving spots like the Blue Hole and colorful coral reefs. The town attracts adventurers, digital nomads, and free spirits with its relaxed vibe, yoga retreats, and Bedouin camps. Visitors can dive, windsurf, or hike through canyons and mountains. Dahab combines bohemian simplicity with natural beauty, creating one of Egypt’s most unique and peaceful seaside experiences."
            ,Image="~/Images/Destinations/Dahab.jpeg"
        },
        new Destination {
            Id = 23, Name = "Siwa Oasis",
            Description = "Siwa Oasis, deep in Egypt’s Western Desert, is a mystical haven of palm trees, salt lakes, and ancient temples. It’s famous for the Oracle Temple of Amun, visited by Alexander the Great, and for its natural springs like Cleopatra’s Bath. The local Siwan culture, with its Berber roots, gives the oasis a unique identity. Visitors can explore the Shali Fortress, enjoy sandboarding, and watch sunsets over the Great Sand Sea. Siwa is Egypt’s most enchanting blend of nature, history, and peace."
            ,Image="~/Images/Destinations/siwa.jpeg"
        },
        new Destination {
            Id = 24, Name = "Matrouh",
            Description = "Marsa Matrouh, along Egypt’s northwestern coast, is known for its crystal-clear waters and white sandy beaches. It’s a favorite summer destination for Egyptians and tourists alike. The city offers stunning bays like Cleopatra Beach and Agiba Beach, each with turquoise hues that rival the Caribbean. Visitors can also explore nearby ruins and local markets. With its family-friendly atmosphere and relaxed charm, Matrouh is the perfect seaside retreat for sun, sea, and serenity."
            ,Image="~/Images/Destinations/Matrouh.jpeg"
        }
    };
        }


    }
}