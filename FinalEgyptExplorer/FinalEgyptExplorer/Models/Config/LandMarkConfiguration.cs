using FinalEgyptExplorer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace FinalEgyptExplorer.Configuration
{
    internal class LandMarkConfiguration : IEntityTypeConfiguration<LandMark>
    {
        public void Configure(EntityTypeBuilder<LandMark> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(l => l.Entry_Fee)
                   .HasColumnType("decimal(10,2)");

            builder.HasOne(l => l.Destination)
                   .WithMany(d => d.LandMarks)
                   .HasForeignKey(l => l.DestinationId);
        

            builder.ToTable("LandMarks");

            builder.HasData(LoadLandMarks());
        }
        private List<LandMark> LoadLandMarks()
        {
            return new List<LandMark>
    {
        // ---------------------- Cairo ----------------------
        new LandMark { Id = 1, Name = "Egyptian Museum", Entry_Fee = 100, DestinationId = 1 ,Description = "The Egyptian Museum in Cairo is a treasure trove of ancient Egyptian history, housing thousands of artifacts that tell the story of one of the world’s greatest civilizations. From the golden mask of Tutankhamun to royal mummies, it offers visitors an unforgettable journey through time.s" ,ImageUrl="~/Images/Cairo/EgyptionMuseum.jpeg"},
        new LandMark { Id = 2, Name = "Cairo Tower", Entry_Fee = 70, DestinationId = 1 ,Description = "The Cairo Tower rises proudly above the capital, offering breathtaking panoramic views of Cairo and the Nile River. Built in the 1960s, this iconic landmark reflects Egypt’s modern era while honoring its rich heritage through unique lotus-inspired design."
,ImageUrl="~/Images/Cairo/CairoTower.jpg"},
        new LandMark { Id = 3, Name = "Al-Azhar Mosque", Entry_Fee = 0, DestinationId = 1,Description = "Founded in 970 AD, Al-Azhar Mosque is one of the oldest universities and a spiritual beacon in the Islamic world. With its magnificent minarets and elegant courtyards, it stands as a symbol of Egypt’s religious devotion and centuries-old scholarship."
 ,ImageUrl="~/Images/Cairo/Alazhar.jpg"},
        new LandMark { Id = 4, Name = "Khan El Khalili", Entry_Fee = 0, DestinationId = 1,Description = "Khan El Khalili is Cairo’s most famous bazaar, a lively maze of narrow alleys filled with traditional crafts, gold, perfumes, and spices. Established in the 14th century, it captures the spirit of old Cairo and remains a must-visit for anyone seeking authentic Egyptian culture."
 ,ImageUrl="~/Images/Cairo/KhanKhalili.jpeg"},
        new LandMark { Id = 5, Name = "Citadel of Saladin", Entry_Fee = 60, DestinationId = 1,Description = "The Citadel of Saladin, built in the 12th century on Mokattam Hill, once served as a powerful fortress protecting Cairo. Today, it stands as a magnificent historical site featuring grand mosques, museums, and panoramic views over the city."
 ,ImageUrl="~/Images/Cairo/CitiadelofSalah.jpg"},

        // ---------------------- Giza ----------------------
        new LandMark { Id = 6, Name = "Giza Pyramids", Entry_Fee = 200, DestinationId = 2,Description = "The Giza Pyramids are timeless symbols of Egypt, built over 4,500 years ago to honor the pharaohs. As one of the Seven Wonders of the Ancient World, they continue to amaze visitors with their size, mystery, and architectural perfection."
 ,ImageUrl="~/Images/Giza/GizaPyramids.jpg"},
        new LandMark { Id = 7, Name = "Great Sphinx", Entry_Fee = 120, DestinationId = 2 ,Description = "The Great Sphinx guards the Giza Plateau with the body of a lion and the face of a pharaoh, symbolizing strength and wisdom. This ancient monument has inspired awe for thousands of years, standing as one of Egypt’s most enduring icons."
,ImageUrl="~/Images/Giza/GreatSphinx.jpg"},
        new LandMark { Id = 8, Name = "Saqqara Step Pyramid", Entry_Fee = 150, DestinationId = 2,Description = "The Step Pyramid of Saqqara, built for King Djoser in the 27th century BC, is the world’s first stone pyramid. It marks the dawn of Egypt’s architectural genius and offers visitors a glimpse into the early development of pyramid construction."
 ,ImageUrl="~/Images/Giza/SaqqaraStepPyramid.jpg"},
        new LandMark { Id = 9, Name = "Memphis Open-Air Museum", Entry_Fee = 50, DestinationId = 2,Description = "The Memphis Open-Air Museum lies in Egypt’s ancient capital, showcasing colossal statues, sphinxes, and relics from the Old Kingdom. Visitors can wander among these masterpieces and experience the grandeur of Egypt’s earliest dynasties."
 ,ImageUrl="~/Images/Giza/MemphisOpen-AirMuseum.jpg"},
        new LandMark { Id = 10, Name = "Dahshur Pyramids", Entry_Fee = 80, DestinationId = 2 ,Description = "The Dahshur Pyramids, including the Bent and Red Pyramids, showcase the evolution of ancient Egyptian engineering. These lesser-known treasures offer a peaceful and historically rich experience away from the crowds of Giza."
,ImageUrl="~/Images/Giza/DahshurPyramids.jpg"},
        new LandMark { Id = 11, Name = "Solar Boat Museum", Entry_Fee = 60, DestinationId = 2 ,Description = "The Solar Boat Museum in Giza houses the ancient wooden boat of Pharaoh Khufu, discovered beside the Great Pyramid. This beautifully preserved vessel reveals the brilliance of ancient Egyptian craftsmanship and their spiritual beliefs about the afterlife."
,ImageUrl="~/Images/Giza/SolarBoatMuseum.jpeg"},

        // ---------------------- Alexandria ----------------------
        new LandMark { Id = 12, Name = "Bibliotheca Alexandrina", Entry_Fee = 80, DestinationId = 3,Description = "The Bibliotheca Alexandrina stands as a modern revival of the ancient Library of Alexandria, symbolizing knowledge, culture, and innovation. With its futuristic architecture and vast collections, it celebrates Egypt’s enduring legacy as a center of learning."
    ,ImageUrl="~/Images/Alex/Bibliotecha.jpg" },
        new LandMark { Id = 13, Name = "Qaitbay Citadel", Entry_Fee = 50, DestinationId = 3 ,Description = "The Qaitbay Citadel, built in the 15th century on the ruins of the ancient Lighthouse of Alexandria, was a strategic fortress protecting Egypt’s coast. Today, it offers stunning sea views and a deep connection to Alexandria’s maritime history."
,ImageUrl="~/Images/Alex/CitadelofQaitbay.jpg"},
        new LandMark { Id = 14, Name = "Montaza Palace Gardens", Entry_Fee = 25, DestinationId = 3,Description = "The Montaza Palace Gardens combine royal elegance with natural beauty along Alexandria’s Mediterranean shore. Once a royal retreat, the palace and its lush gardens now offer visitors a peaceful escape surrounded by history and charm."
 ,ImageUrl="~/Images/Alex/MontazaPalacegarden.jpg"},
        new LandMark { Id = 15, Name = "Alexandria National Museum", Entry_Fee = 50, DestinationId = 3 ,Description = "The Alexandria National Museum showcases Egypt’s history through artifacts spanning Pharaonic, Greek, Roman, and Islamic eras. Located in a former Italian-style palace, it tells the story of Alexandria’s evolution as a crossroads of civilizations."
,ImageUrl="~/Images/Alex/AlexandriaNationalMuseum.jpg"},
        new LandMark { Id = 16, Name = "Pompey's Pillar", Entry_Fee = 40, DestinationId = 3 ,Description = "Pompey's Pillar is one of Alexandria’s most iconic monuments, standing tall since the Roman era. This massive granite column, built to honor Emperor Diocletian, symbolizes the city’s ancient grandeur and architectural brilliance."
, ImageUrl = "~/Images/Alex/PompeysPillar.jpg"},
        new LandMark { Id = 17, Name = "Stanley Bridge", Entry_Fee = 0, DestinationId = 3 ,Description = "Stanley Bridge is a modern architectural gem linking Alexandria’s Corniche with the Mediterranean. Its elegant design and coastal views make it both a scenic attraction and a symbol of the city’s blend of history and modernity."
, ImageUrl = "~/Images/Alex/StanleybridgeinAlexandria.jpg"},

        // ---------------------- Luxor ----------------------
        new LandMark { Id = 18, Name = "Karnak Temple", Entry_Fee = 150, DestinationId = 4,Description = "The Karnak Temple in Luxor is one of the largest religious complexes ever built, dedicated to the god Amun-Ra. Its towering columns, statues, and sacred lakes reveal the grandeur of ancient Egyptian worship and architectural mastery."
 , ImageUrl = "~/Images/Luxor/KarnakTemple.jpeg"},
        new LandMark { Id = 19, Name = "Luxor Temple", Entry_Fee = 100, DestinationId = 4 ,Description = "Luxor Temple, located on the east bank of the Nile, was dedicated to the rejuvenation of kingship. Illuminated beautifully at night, it stands as a timeless monument linking Egypt’s glorious past with its vibrant present."
, ImageUrl = "~/Images/Luxor/LuxorTemple.jpeg"},
        new LandMark { Id = 20, Name = "Valley of the Kings", Entry_Fee = 240, DestinationId = 4,Description = "The Valley of the Kings in Luxor is the burial site of Egypt’s most famous pharaohs, including Tutankhamun. Hidden in desert cliffs, its richly decorated tombs reveal the art, beliefs, and mysteries of the afterlife in ancient Egypt."
            , ImageUrl = "~/Images/Luxor/ValleyoftheKings.jpeg"},
        new LandMark { Id = 21, Name = "Hatshepsut Temple", Entry_Fee = 140, DestinationId = 4,Description = "The Temple of Hatshepsut at Deir el-Bahari is a masterpiece of ancient Egyptian architecture, built for Egypt’s first female pharaoh. Its terraces blend harmoniously with the surrounding cliffs, symbolizing power and divine harmony."
 , ImageUrl = "~/Images/Luxor/HatshepsutTemple.jpeg"},
        new LandMark { Id = 22, Name = "Colossi of Memnon", Entry_Fee = 0, DestinationId = 4,Description = "The Colossi of Memnon are two massive stone statues guarding the entrance to Amenhotep III’s mortuary temple. Standing tall for over 3,000 years, they continue to awe visitors with their scale and silent majesty."
 , ImageUrl = "~/Images/Luxor/ColossiofMemnon.jpeg"},
        new LandMark { Id = 23, Name = "Luxor Museum", Entry_Fee = 100, DestinationId = 4,Description = "The Luxor Museum displays a carefully curated collection of artifacts from Thebes, including statues, jewelry, and mummies. It offers a refined and intimate look into the artistry and daily life of ancient Egypt."
 , ImageUrl = "~/Images/Luxor/LuxorMuseum.jpeg"},

        // ---------------------- Aswan ----------------------
        new LandMark { Id = 24, Name = "Philae Temple", Entry_Fee = 150, DestinationId = 5,Description = "The Temple of Philae, dedicated to the goddess Isis, is one of Egypt’s most enchanting monuments. Rescued from flooding during the construction of the Aswan High Dam, it remains a symbol of love, faith, and ancient beauty."
 , ImageUrl = "~/Images/Aswan/PhilaeTemple.jpg"},
        new LandMark { Id = 25, Name = "Aswan High Dam", Entry_Fee = 30, DestinationId = 5,Description = "The Aswan High Dam is one of Egypt’s greatest modern achievements, controlling the Nile’s floods and providing hydroelectric power. It represents Egypt’s journey from ancient civilization to modern nationhood."
 , ImageUrl = "~/Images/Aswan/AswanHighDamNorth.jpg"},
        new LandMark { Id = 26, Name = "Nubian Museum", Entry_Fee = 100, DestinationId = 5,Description = "The Nubian Museum in Aswan celebrates the rich heritage of Nubia through artifacts, sculptures, and cultural exhibits. It preserves the story of a people deeply connected to the Nile and the roots of ancient African civilization."
 , ImageUrl = "~/Images/Aswan/NubianMuseum.jpg"},
        new LandMark { Id = 27, Name = "Unfinished Obelisk", Entry_Fee = 60, DestinationId = 5,Description = "The Unfinished Obelisk in Aswan reveals how ancient Egyptians carved their massive monuments from granite quarries. Left incomplete due to cracks, it offers a fascinating glimpse into ancient engineering techniques."
 , ImageUrl = "~/Images/Aswan/UnfinishedObeliskinAswan.jpg"},
        new LandMark { Id = 28, Name = "Elephantine Island", Entry_Fee = 50, DestinationId = 5,Description = "Elephantine Island, located in the Nile near Aswan, was once a vital trading center and home to temples of Khnum and Satis. Today, it offers serene landscapes, Nubian villages, and archaeological remains that link Egypt’s past and present."
 , ImageUrl = "~/Images/Aswan/Elephantine.jpeg"},
        new LandMark { Id = 29, Name = "Abu Simbel Temples", Entry_Fee = 260, DestinationId = 5 ,Description = "The Abu Simbel Temples, carved into solid rock by Ramses II, are among Egypt’s most awe-inspiring monuments. Relocated to avoid flooding by the Aswan High Dam, they remain a testament to ancient power and modern preservation."
, ImageUrl = "~/Images/Aswan/AbuSimbelTemples.jpeg"},

     // ---------------------- Sharm El Sheikh ----------------------
new LandMark {
    Id = 30,
    Name = "Ras Mohammed National Park",
    Entry_Fee = 200,
    DestinationId = 6,
    Description = "Ras Mohammed National Park, located at the southern tip of Sinai, is a paradise for divers and nature lovers. Known for its coral reefs, marine life, and crystal-clear waters, it showcases Egypt’s natural beauty beyond its ancient monuments.",
    ImageUrl = "~/Images/SharmElshiekh/RasMohammedNationalPark.jpeg"
},
new LandMark {
    Id = 31,
    Name = "Naama Bay",
    Entry_Fee = 0,
    DestinationId = 6,
    Description = "Naama Bay is the vibrant heart of Sharm El Sheikh, known for its golden beaches, lively nightlife, and clear Red Sea waters. It’s a hub for tourists seeking both relaxation and adventure, blending modern comfort with the natural beauty of Sinai.",
    ImageUrl = "~/Images/SharmElshiekh/NaamaBay.jpeg"
},
new LandMark {
    Id = 32,
    Name = "SOHO Square",
    Entry_Fee = 0,
    DestinationId = 6,
    Description = "SOHO Square in Sharm El Sheikh offers a world-class entertainment experience with restaurants, shops, ice skating, and live shows. It combines luxury and leisure, making it a must-visit destination for modern travelers in Egypt.",
    ImageUrl = "~/Images/SharmElshiekh/SOHOSquare.jpeg"
},
new LandMark {
    Id = 33,
    Name = "Old Market",
    Entry_Fee = 0,
    DestinationId = 6,
    Description = "The Old Market of Sharm El Sheikh is a bustling area filled with traditional shops, spices, and souvenirs. With its authentic atmosphere and vibrant energy, it gives visitors a glimpse into local Egyptian culture and daily life.",
    ImageUrl = "~/Images/SharmElshiekh/OldMarket.jpeg"
},
new LandMark {
    Id = 34,
    Name = "Shark's Bay",
    Entry_Fee = 0,
    DestinationId = 6,
    Description = "Shark’s Bay is a tranquil paradise in Sharm El Sheikh, famous for its coral reefs and luxurious resorts. The bay attracts divers and snorkelers from around the world to explore its colorful underwater life.",
    ImageUrl = "~/Images/SharmElshiekh/SharksBay.jpeg"
},
new LandMark {
    Id = 35,
    Name = "Saint Catherine Monastery",
    Entry_Fee = 120,
    DestinationId = 6,
    Description = "Saint Catherine Monastery, located at the foot of Mount Sinai, is one of the oldest Christian monasteries in the world. Built in the 6th century, it houses priceless icons and manuscripts, symbolizing peace and faith across centuries.",
    ImageUrl = "~/Images/SharmElshiekh/SaintCatherineMonastery.jpeg"
},


  // ---------------------- Hurghada ----------------------
new LandMark {
    Id = 36,
    Name = "Giftun Island",
    Entry_Fee = 150,
    DestinationId = 7,
    Description = "Giftun Island, off the coast of Hurghada...",
    ImageUrl = "~/Images/Hurghada/GiftunIsland.jpeg"
},
new LandMark {
    Id = 37,
    Name = "Hurghada Marina",
    Entry_Fee = 0,
    DestinationId = 7,
    Description = "Hurghada Marina is a modern waterfront promenade...",
    ImageUrl = "~/Images/Hurghada/HurghadaMarina.jpeg"
},
new LandMark {
    Id = 38,
    Name = "El Dahar Old Town",
    Entry_Fee = 0,
    DestinationId = 7,
    Description = "El Dahar Old Town in Hurghada is the city’s historic heart...",
    ImageUrl = "~/Images/Hurghada/ElDaharOldTown.jpeg"
},
new LandMark {
    Id = 39,
    Name = "Sand City Hurghada",
    Entry_Fee = 100,
    DestinationId = 7,
    Description = "Sand City Hurghada is Egypt’s only open-air sand sculpture museum...",
    ImageUrl = "~/Images/Hurghada/SandCityHurghada.jpeg"
},
new LandMark {
    Id = 40,
    Name = "Hurghada Grand Aquarium",
    Entry_Fee = 180,
    DestinationId = 7,
    Description = "The Hurghada Grand Aquarium takes visitors on a journey through marine life...",
    ImageUrl = "~/Images/Hurghada/HurghadaGrandAquarium.jpeg"
},
new LandMark {
    Id = 41,
    Name = "Makadi Water World",
    Entry_Fee = 250,
    DestinationId = 7,
    Description = "Makadi Water World is one of Egypt’s largest water parks...",
    ImageUrl = "~/Images/Hurghada/MakadiWaterWorld.jpeg"
},


  // ---------------------- Fayoum ----------------------
new LandMark {
    Id = 42,
    Name = "Wadi El Rayan Waterfalls",
    Entry_Fee = 50,
    DestinationId = 8,
    Description = "Wadi El Rayan Waterfalls in Fayoum are Egypt’s only waterfalls...",
    ImageUrl = "~/Images/Fayoum/WadiElRayanWaterfalls.jpeg"
},
new LandMark {
    Id = 43,
    Name = "Wadi El Hitan",
    Entry_Fee = 100,
    DestinationId = 8,
    Description = "Wadi El Hitan, or the Valley of the Whales...",
    ImageUrl = "~/Images/Fayoum/WadiElHitan.jpeg"
},
new LandMark {
    Id = 44,
    Name = "Qarun Lake",
    Entry_Fee = 0,
    DestinationId = 8,
    Description = "Qarun Lake in Fayoum is one of the oldest natural lakes...",
    ImageUrl = "~/Images/Fayoum/QarunLake.jpeg"
},
new LandMark {
    Id = 45,
    Name = "Tunis Village",
    Entry_Fee = 0,
    DestinationId = 8,
    Description = "Tunis Village in Fayoum is a charming artistic community...",
    ImageUrl = "~/Images/Fayoum/TunisVillage.jpeg"
},
new LandMark {
    Id = 46,
    Name = "Kom Oshim Museum",
    Entry_Fee = 30,
    DestinationId = 8,
    Description = "Kom Oshim Museum displays artifacts from the ancient city of Karanis...",
    ImageUrl = "~/Images/Fayoum/KomOshimMuseum.jpeg"
},
new LandMark {
    Id = 47,
    Name = "Madinet Madi Temple",
    Entry_Fee = 40,
    DestinationId = 8,
    Description = "Madinet Madi Temple in Fayoum dates back to the Middle Kingdom...",
    ImageUrl = "~/Images/Fayoum/MadinetMadiTemple.jpeg"
},


     // ---------------------- Sinai ----------------------
new LandMark {
    Id = 48,
    Name = "Mount Sinai",
    Entry_Fee = 120,
    DestinationId = 9,
    Description = "Mount Sinai, also known as Jebel Musa...",
    ImageUrl = "~/Images/Sinai/MountSinai.jpeg"
},
new LandMark {
    Id = 49,
    Name = "Saint Catherine’s Monastery",
    Entry_Fee = 80,
    DestinationId = 9,
    Description = "Saint Catherine’s Monastery, nestled in the Sinai Mountains...",
    ImageUrl = "~/Images/Sinai/SaintCatherinesMonastery.jpeg"
},
new LandMark {
    Id = 50,
    Name = "Colored Canyon",
    Entry_Fee = 100,
    DestinationId = 9,
    Description = "The Colored Canyon in Sinai is a natural wonder...",
    ImageUrl = "~/Images/Sinai/ColoredCanyon.jpeg"
},
new LandMark {
    Id = 51,
    Name = "Blue Hole Dahab",
    Entry_Fee = 50,
    DestinationId = 9,
    Description = "The Blue Hole in Dahab is one of the world’s most famous diving sites...",
    ImageUrl = "~/Images/Sinai/BlueHoleDahab.jpeg"
},
new LandMark {
    Id = 52,
    Name = "Abu Galum Reserve",
    Entry_Fee = 70,
    DestinationId = 9,
    Description = "Abu Galum Reserve, located between Dahab and Nuweiba...",
    ImageUrl = "~/Images/Sinai/AbuGalumReserve.jpeg"
},
new LandMark {
    Id = 53,
    Name = "Nuweiba Castle",
    Entry_Fee = 30,
    DestinationId = 9,
    Description = "Nuweiba Castle, built during the Ottoman era...",
    ImageUrl = "~/Images/Sinai/NuweibaCastle.jpeg"
},


        // ---------------------- Marsa Alam ----------------------
new LandMark {
    Id = 54,
    Name = "Abu Dabbab Bay",
    Entry_Fee = 50,
    DestinationId = 10,
    Description = "Abu Dabbab Bay in Marsa Alam is a paradise for snorkelers...",
    ImageUrl = "~/Images/MarsaAlam/AbuDabbabBay.jpeg"
},
new LandMark {
    Id = 55,
    Name = "Sataya Dolphin Reef",
    Entry_Fee = 200,
    DestinationId = 10,
    Description = "Sataya Dolphin Reef, also known as Dolphin House...",
    ImageUrl = "~/Images/MarsaAlam/SatayaDolphinReef.jpeg"
},
new LandMark {
    Id = 56,
    Name = "El Qulan Mangrove Forest",
    Entry_Fee = 30,
    DestinationId = 10,
    Description = "El Qulan Mangrove Forest in Marsa Alam is a unique coastal ecosystem...",
    ImageUrl = "~/Images/MarsaAlam/ElQulanMangroveForest.jpeg"
},
new LandMark {
    Id = 57,
    Name = "Wadi El Gemal National Park",
    Entry_Fee = 100,
    DestinationId = 10,
    Description = "Wadi El Gemal National Park in Marsa Alam covers both desert and sea...",
    ImageUrl = "~/Images/MarsaAlam/WadiElGemalNationalPark.jpeg"
},
new LandMark {
    Id = 58,
    Name = "Port Ghalib Marina",
    Entry_Fee = 0,
    DestinationId = 10,
    Description = "Port Ghalib Marina is a luxurious gateway to the Red Sea...",
    ImageUrl = "~/Images/MarsaAlam/PortGhalibMarina.jpeg"
},
new LandMark {
    Id = 59,
    Name = "Samadai Dolphin House",
    Entry_Fee = 150,
    DestinationId = 10,
    Description = "Samadai Dolphin House, near Marsa Alam...",
    ImageUrl = "~/Images/MarsaAlam/SamadaiDolphinHouse.jpeg"
},

//Dahab
new LandMark {
    Id = 61,
    Name = "Lighthouse Reef",
    Entry_Fee = 0,
    DestinationId = 19,
    Description = "Lighthouse Reef in Dahab is a popular dive and snorkeling site known for its calm waters and rich marine life. It’s ideal for both beginners and experienced divers exploring the Red Sea.",
    ImageUrl = "~/Images/Dahab/LighthouseReef.jpeg"
},
new LandMark {
    Id = 64,
    Name = "Wadi Gnai",
    Entry_Fee = 20,
    DestinationId = 19,
    Description = "Wadi Gnai in Dahab is a stunning desert valley surrounded by mountains, ideal for hiking, rock climbing, and off-road adventures. It showcases the serene beauty of Sinai’s landscapes.",
    ImageUrl = "~/Images/Dahab/WadiGnai.jpeg"
},


        // ---------------------- Suez ----------------------
      new LandMark {
    Id = 66,
    Name = "Suez Canal House",
    Entry_Fee = 0,
    DestinationId = 11,
    Description = "The Suez Canal House, located at the canal’s entrance, served as the residence for engineers during the canal’s construction. It stands as a historic reminder of Egypt’s engineering triumph and global trade legacy.",
    ImageUrl = "~/Images/Suez/SuezCanalHouse.jpeg"
},
new LandMark {
    Id = 67,
    Name = "Suez National Museum",
    Entry_Fee = 40,
    DestinationId = 11,
    Description = "The Suez National Museum tells the story of Egypt’s connection between continents, featuring exhibits about the Suez Canal’s history and the region’s cultural heritage.",
    ImageUrl = "~/Images/Suez/SuezNationalMuseum.jpeg"
},

       // ---------------------- Siwa Oasis ----------------------
new LandMark {
    Id = 75,
    Name = "Cleopatra Spring",
    Entry_Fee = 20,
    DestinationId = 23,
    Description = "Cleopatra Spring in Siwa Oasis is a natural pool where legend says Queen Cleopatra once bathed. Surrounded by palm trees and ancient ruins, it’s a serene and refreshing desert escape.",
    ImageUrl = "~/Images/Siwa/CleopatraSpring.jpeg"
},
new LandMark {
    Id = 76,
    Name = "Temple of the Oracle",
    Entry_Fee = 30,
    DestinationId = 23,
    Description = "The Temple of the Oracle in Siwa is an ancient sanctuary dedicated to Amun, where Alexander the Great was declared son of the god. It remains one of Egypt’s most mysterious and sacred sites.",
    ImageUrl = "~/Images/Siwa/TempleOfTheOracle.jpeg"
},
new LandMark {
    Id = 77,
    Name = "Shali Fortress",
    Entry_Fee = 10,
    DestinationId = 23,
    Description = "Shali Fortress, built from kershef (mud and salt), is the ancient heart of Siwa Oasis. Though partially in ruins, it still dominates the skyline and reflects Siwa’s unique desert architecture.",
    ImageUrl = "~/Images/Siwa/ShaliFortress.jpeg"
},
new LandMark {
    Id = 78,
    Name = "Fatnas Island",
    Entry_Fee = 20,
    DestinationId = 23,
    Description = "Fatnas Island, surrounded by palm trees and salt lakes in Siwa Oasis, is a peaceful paradise for watching desert sunsets. It offers stunning natural views and deep serenity.",
    ImageUrl = "~/Images/Siwa/FatnasIsland.jpeg"
},
new LandMark {
    Id = 79,
    Name = "Great Sand Sea",
    Entry_Fee = 0,
    DestinationId = 23,
    Description = "The Great Sand Sea stretches between Egypt and Libya, forming one of the world’s largest sand dune fields. Its endless golden waves attract adventurers seeking a true desert experience.",
    ImageUrl = "~/Images/Siwa/GreatSandSea.jpeg"
},
new LandMark {
    Id = 80,
    Name = "Mountain of the Dead",
    Entry_Fee = 40,
    DestinationId = 23,
    Description = "The Mountain of the Dead in Siwa Oasis is an ancient necropolis filled with tombs from the Pharaonic, Greek, and Roman periods. It offers a fascinating journey into Siwa’s long and layered history.",
    ImageUrl = "~/Images/Siwa/MountainOfTheDead.jpeg"
},


      // ---------------------- Matrouh ----------------------
new LandMark {
    Id = 81,
    Name = "Cleopatra Beach",
    Entry_Fee = 0,
    DestinationId = 24,
    Description = "Cleopatra Beach in Marsa Matrouh is famous for its crystal-clear turquoise waters and smooth white sands. Legend says Queen Cleopatra once swam here, making it both a natural paradise and a place of historical romance.",
    ImageUrl = "~/Images/Matrouh/CleopatraBeach.jpeg"
},
new LandMark {
    Id = 82,
    Name = "Marsaa Matrouh Corniche",
    Entry_Fee = 0,
    DestinationId = 24,
    Description = "The Marsa Matrouh Corniche stretches along the city’s coastline, offering breathtaking views of the Mediterranean Sea. It’s the perfect place for evening walks, local cuisine, and experiencing the charm of Egypt’s north coast.",
    ImageUrl = "~/Images/Matrouh/MarsaaMatrouhCorniche.jpeg"
},
new LandMark {
    Id = 83,
    Name = "Al Aghla Beach",
    Entry_Fee = 0,
    DestinationId = 24,
    Description = "Al Aghla Beach in Marsa Matrouh is known for its calm waves, golden sand, and clear waters. It provides a relaxing escape for families and travelers seeking tranquility and natural beauty.",
    ImageUrl = "~/Images/Matrouh/AlAghlaBeach.jpeg"
},

    };
        }


    }




}

    

