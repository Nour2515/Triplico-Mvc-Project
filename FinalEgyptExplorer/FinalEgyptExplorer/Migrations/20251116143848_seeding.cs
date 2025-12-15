using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalEgyptExplorer.Migrations
{
    /// <inheritdoc />
    public partial class seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Destinations",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Cairo, Egypt’s bustling capital, is a vibrant city where ancient history meets modern life. It sits along the Nile River and is home to iconic landmarks like the Great Pyramids of Giza, the Sphinx, and the Egyptian Museum. The city buzzes with energy, from the lively markets of Khan El Khalili to the quiet beauty of Al-Azhar Park. Cairo offers an extraordinary mix of pharaonic treasures, Islamic architecture, and contemporary culture, making it a true window into Egypt’s timeless spirit and modern heartbeat.", "Cairo" },
                    { 2, "Giza, on the Nile’s west bank, is synonymous with Egypt’s most famous monuments—the Pyramids and the Sphinx. This ancient necropolis embodies the greatness of Egypt’s Old Kingdom and stands as a symbol of humanity’s engineering genius. Visitors can explore the Solar Boat Museum, watch a sound and light show, or enjoy panoramic desert views. Beyond history, Giza also boasts vibrant local neighborhoods, cafes, and a modern connection to Cairo. It’s the place where myth, mystery, and civilization meet under the Egyptian sun.", "Giza" },
                    { 3, "Alexandria, Egypt’s Mediterranean gem, blends sea breeze with history. Founded by Alexander the Great, it was once home to the Great Library and Lighthouse, wonders of the ancient world. Today, visitors explore the Bibliotheca Alexandrina, Qaitbay Citadel, and Montaza Palace Gardens. The corniche stretches for miles along the sea, dotted with seafood restaurants and cafes. Alexandria’s charm lies in its fusion of Greek, Roman, and Egyptian influences, offering travelers a poetic journey through history, culture, and coastal serenity.", "Alexandria" },
                    { 4, "Luxor, known as the world’s greatest open-air museum, stands on the ruins of ancient Thebes. It’s home to the grand temples of Karnak and Luxor, and across the Nile lies the Valley of the Kings, where pharaohs like Tutankhamun were laid to rest. Visitors can take hot-air balloon rides, Nile cruises, and explore colossal statues and hieroglyph-covered tombs. Luxor embodies the glory of Egypt’s golden age and offers a deeply spiritual atmosphere, blending history, beauty, and mystery in one magnificent destination.", "Luxor" },
                    { 5, "Aswan, in southern Egypt, is a tranquil city along the Nile, known for its Nubian culture and scenic beauty. Landmarks include Philae Temple, dedicated to the goddess Isis, the Unfinished Obelisk, and the majestic High Dam. Visitors can enjoy felucca rides at sunset, explore Elephantine Island, or visit colorful Nubian villages. Aswan’s relaxed pace and warm hospitality make it a peaceful retreat. With its golden desert landscapes and vibrant traditions, Aswan offers an authentic experience of Egypt’s timeless charm.", "Aswan" },
                    { 6, "Sharm El Sheikh, on the southern tip of the Sinai Peninsula, is a paradise of turquoise waters and coral reefs. It’s a world-renowned diving and snorkeling destination, featuring Ras Mohammed National Park and the Straits of Tiran. The resort city also offers luxury hotels, nightlife, and desert adventures like quad biking and camel safaris. Visitors can climb Mount Sinai or explore Bedouin culture under starlit skies. Sharm perfectly balances relaxation, adventure, and natural wonder, making it a jewel of the Red Sea.", "Sharm El Sheikh" },
                    { 7, "Hurghada, once a small fishing village, has become one of Egypt’s most popular Red Sea resorts. Stretching along crystal-clear waters, it offers endless opportunities for snorkeling, diving, and kitesurfing. The city’s Marina Boulevard and vibrant bazaars attract travelers from around the world. Beyond the beaches, visitors can explore desert safaris and Bedouin camps. With its blend of sun, sand, and sea, Hurghada is the perfect escape for relaxation and fun, offering a laid-back yet lively coastal experience.", "Hurghada" },
                    { 8, "Fayoum, Egypt’s hidden oasis, is a landscape of lakes, waterfalls, and ancient wonders. Only a short drive from Cairo, it’s home to Wadi El Rayan and Wadi Al-Hitan, a UNESCO site known for prehistoric whale fossils. Visitors can enjoy birdwatching, desert safaris, and pottery villages like Tunis. Fayoum’s mix of nature, history, and tranquility makes it an eco-friendly paradise. It’s where the desert meets water, offering a refreshing and authentic Egyptian experience away from the crowds.", "Fayoum" },
                    { 9, "The Sinai Peninsula bridges Africa and Asia, combining sacred heritage with breathtaking nature. It’s home to Mount Sinai and St. Catherine’s Monastery, two of the world’s oldest spiritual landmarks. Beyond its religious importance, Sinai offers dramatic mountains, pristine beaches, and coral-filled seas. Visitors can hike trails, dive in the Gulf of Aqaba, or camp under starry skies. Its raw beauty and spiritual aura make Sinai one of Egypt’s most magical and diverse destinations for adventure and reflection.", "Sinai" },
                    { 10, "Marsa Alam, on Egypt’s southern Red Sea coast, is a paradise for divers and nature lovers. Its untouched reefs, turquoise lagoons, and golden beaches attract those seeking peace and adventure. The region is famous for dolphin encounters at Sataya Reef and the stunning Elphinstone Reef. Luxury resorts blend seamlessly with desert scenery, offering serenity and comfort. Whether exploring coral gardens or desert mountains, Marsa Alam provides an exclusive, tranquil escape from the ordinary.", "Marsa Alam" },
                    { 11, "Suez, located at the southern entrance of the Suez Canal, connects the Mediterranean to the Red Sea. It’s a city of strategic importance and maritime heritage. Visitors can watch massive ships pass through the canal, visit the Suez National Museum, or relax by the Gulf of Suez. The city played a key role in modern Egyptian history and remains a hub of commerce and culture. Suez combines industrial energy with coastal beauty, symbolizing Egypt’s gateway between continents and seas.", "Suez" },
                    { 12, "Ismailia, known as the ‘City of Beauty and Enchantment,’ sits along the Suez Canal. Its tree-lined streets, lakes, and colonial-era villas give it a peaceful charm. The city is popular for its clean air, greenery, and cultural heritage. Visitors can enjoy boating on Lake Timsah, visit the Ismailia Museum, or attend the annual film festival. Ismailia offers a calm, elegant retreat with a blend of modern comfort and historical significance along Egypt’s most vital waterway.", "Ismailia" },
                    { 13, "Port Said, at the northern gateway of the Suez Canal, is a lively port city rich in history. It features 19th-century architecture, bustling markets, and stunning sea views. Visitors can explore the Maritime Museum, the Suez Canal Authority Building, or take a ferry to Port Fouad. The city’s mix of cultures and maritime spirit gives it a unique character. Port Said stands as a symbol of Egypt’s modern identity, bridging the Mediterranean and the canal with energy and charm.", "Port Said" },
                    { 14, "Minya, in Upper Egypt, is often called the ‘Bride of the Nile’ for its natural beauty and cultural depth. The city is surrounded by archaeological sites like Beni Hassan’s tombs and Tuna El-Gebel. Minya offers scenic Nile views, authentic local markets, and a welcoming community. It’s a place where visitors can experience traditional Egyptian life while exploring ancient treasures. Minya’s charm lies in its blend of history, hospitality, and serenity, making it an undiscovered gem of the Nile Valley.", "Minya" },
                    { 15, "Beni Suef, south of Cairo, is an agricultural heartland known for its peaceful rural charm and historical depth. The area is dotted with ancient ruins from Egypt’s Middle Kingdom and scenic Nile landscapes. Visitors can explore Meidum Pyramid nearby or enjoy boat rides along quiet riverbanks. The city offers a glimpse into authentic Egyptian countryside life, with friendly locals and cultural festivals. Beni Suef’s simplicity and heritage make it a warm, genuine destination for those seeking tranquility and tradition.", "Beni Suef" },
                    { 16, "Assiut is one of Upper Egypt’s oldest cities, blending ancient history with a vibrant modern culture. Once a key trading center, it now serves as an educational and agricultural hub. The city features monasteries, mosques, and archaeological sites, including Meir tombs and Deir El-Muharraq Monastery. Visitors can experience the authentic life of Upper Egypt, surrounded by the Nile’s fertile lands and mountainous horizons. Assiut’s character reflects resilience, heritage, and the heartbeat of Egypt’s southern soul.", "Assiut" },
                    { 17, "Sohag, on the west bank of the Nile, is a serene city steeped in Coptic and Pharaonic history. It’s home to the Red Monastery and White Monastery, masterpieces of early Christian architecture. Visitors can also explore the ancient city of Abydos, one of Egypt’s most sacred sites dedicated to Osiris. Sohag offers a peaceful atmosphere with strong cultural traditions, local crafts, and rural beauty. It’s a destination where spirituality and history blend in a timeless harmony.", "Sohag" },
                    { 18, "Qena, located near Luxor, is best known for the magnificent Dendera Temple Complex dedicated to the goddess Hathor. The city is a cultural and agricultural center with a strong local identity. Visitors can explore pottery workshops, Nile-side cafes, and traditional souks. The temple’s astronomical ceiling and carvings attract archaeologists and travelers alike. Qena combines ancient art, warm hospitality, and the charm of Upper Egypt, making it a meaningful stop for anyone exploring the Nile Valley.", "Qena" },
                    { 19, "Dahab, meaning ‘gold’ in Arabic, is a laid-back beach town on the Sinai Peninsula. It’s famous for its diving spots like the Blue Hole and colorful coral reefs. The town attracts adventurers, digital nomads, and free spirits with its relaxed vibe, yoga retreats, and Bedouin camps. Visitors can dive, windsurf, or hike through canyons and mountains. Dahab combines bohemian simplicity with natural beauty, creating one of Egypt’s most unique and peaceful seaside experiences.", "Dahab" },
                    { 20, "Nuweiba, on the Gulf of Aqaba, is a tranquil Red Sea town surrounded by mountains and desert. It’s a haven for campers, divers, and nature lovers. The beaches are quiet and pristine, with cozy huts and clear waters. Nearby, visitors can explore Colored Canyon and Mount Sinai. Nuweiba’s charm lies in its simplicity and serenity, offering a place to disconnect from modern life. It’s perfect for travelers seeking peaceful nature and authentic Bedouin hospitality.", "Nuweiba" },
                    { 21, "Taba, near Egypt’s border with Israel, is a scenic coastal resort with dramatic mountains and clear blue waters. It’s known for its coral reefs, luxurious resorts, and the beautiful Fjord Bay. Visitors can snorkel, dive, or take boat trips to Pharaoh’s Island and its ancient fortress. Taba also serves as a gateway to the Sinai desert and nearby Middle Eastern destinations. With its breathtaking landscapes and quiet beaches, Taba offers both adventure and relaxation at the crossroads of continents.", "Taba" },
                    { 22, "El Alamein, on Egypt’s northern coast, is a city of history and peace. Known for the pivotal World War II battles, it’s home to military museums and cemeteries honoring soldiers from around the world. Beyond history, El Alamein boasts pristine beaches, turquoise seas, and modern resorts. Visitors can relax, explore, and reflect amid a landscape where war once raged but peace now reigns. It’s a place where memory, beauty, and Mediterranean charm unite.", "El Alamein" },
                    { 23, "Siwa Oasis, deep in Egypt’s Western Desert, is a mystical haven of palm trees, salt lakes, and ancient temples. It’s famous for the Oracle Temple of Amun, visited by Alexander the Great, and for its natural springs like Cleopatra’s Bath. The local Siwan culture, with its Berber roots, gives the oasis a unique identity. Visitors can explore the Shali Fortress, enjoy sandboarding, and watch sunsets over the Great Sand Sea. Siwa is Egypt’s most enchanting blend of nature, history, and peace.", "Siwa Oasis" },
                    { 24, "Marsa Matrouh, along Egypt’s northwestern coast, is known for its crystal-clear waters and white sandy beaches. It’s a favorite summer destination for Egyptians and tourists alike. The city offers stunning bays like Cleopatra Beach and Agiba Beach, each with turquoise hues that rival the Caribbean. Visitors can also explore nearby ruins and local markets. With its family-friendly atmosphere and relaxed charm, Matrouh is the perfect seaside retreat for sun, sea, and serenity.", "Matrouh" },
                    { 25, "The New Valley, Egypt’s largest governorate by area, lies in the Western Desert and offers a unique blend of oases, history, and nature. It includes Kharga, Dakhla, and Farafra oases, each rich with temples, dunes, and hot springs. Visitors can explore the Hibis Temple, white desert formations, and local crafts. The New Valley represents Egypt’s untouched beauty and potential for sustainable eco-tourism. It’s a hidden treasure where tranquility and adventure coexist under endless desert skies.", "New Valley" }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Description", "DestinationId", "Name", "rating" },
                values: new object[,]
                {
                    { 1, "5-star hotel overlooking the Pyramids of Giza.", 1, "Marriott Mena House", 5m },
                    { 2, "Luxury hotel in Garden City with Nile views.", 1, "Kempinski Nile Hotel", 5m },
                    { 3, "Upscale hotel offering Nile views and fine dining.", 1, "Four Seasons Cairo Nile Plaza", 5m },
                    { 4, "Modern hotel in downtown Cairo near Tahrir Square.", 1, "Steigenberger El Tahrir", 4m },
                    { 5, "Elegant riverside hotel with casino and restaurants.", 1, "Conrad Cairo", 5m },
                    { 6, "Iconic hotel overlooking the Nile River.", 1, "Ramses Hilton", 4m },
                    { 7, "Luxury hotel with infinity pool and Nile view.", 1, "Sofitel Cairo Nile El Gezirah", 5m },
                    { 8, "Upscale hotel with rooftop pool and Nile view.", 1, "Fairmont Nile City", 5m },
                    { 9, "Historic palace hotel in Zamalek.", 1, "Cairo Marriott Hotel", 5m },
                    { 10, "Ultra-luxury hotel with spa and premium dining.", 1, "The St. Regis Cairo", 5m },
                    { 11, "Hotel with views of the Great Pyramids.", 2, "Le Méridien Pyramids Hotel & Spa", 5m },
                    { 12, "Guesthouse directly facing the Pyramids.", 2, "Pyramids View Inn", 4m },
                    { 13, "Elegant hotel near Giza Plateau.", 2, "Steigenberger Pyramids Cairo", 5m },
                    { 14, "Budget hotel with direct pyramid view.", 2, "Guardian Guest House", 3m },
                    { 15, "Affordable hotel with rooftop terrace.", 2, "Hayat Pyramids View Hotel", 4m },
                    { 16, "Historic hotel near the Pyramids.", 2, "Marriott Mena House", 5m },
                    { 17, "Cozy hotel with panoramic pyramid views.", 2, "Pyramids Planet Hotel", 3m },
                    { 18, "Modern hotel close to the archaeological area.", 2, "Cairo Pyramids Hotel", 4m },
                    { 19, "Small hotel offering breakfast with view.", 2, "Nine Pyramids View Hotel", 3m },
                    { 20, "Contemporary hotel with pool and dining.", 2, "Golden Tulip Pyramids", 4m },
                    { 21, "5-star hotel on the Nile with spa.", 4, "Hilton Luxor Resort & Spa", 5m },
                    { 22, "Luxurious hotel with Nile views.", 4, "Steigenberger Nile Palace", 5m },
                    { 23, "Historic Victorian palace hotel.", 4, "Sofitel Winter Palace Luxor", 5m },
                    { 24, "Mid-range hotel on the West Bank.", 4, "Nile Valley Hotel", 4m },
                    { 25, "Family-friendly hotel near the Nile.", 4, "Aracan Eatabe Luxor Hotel", 4m },
                    { 26, "Elegant hotel with Nile views.", 4, "Sonesta St. George Hotel", 5m },
                    { 27, "Large hotel with multiple pools.", 4, "Pyramisa Isis Hotel", 4m },
                    { 28, "Small hotel overlooking Luxor Temple.", 4, "Nefertiti Hotel", 3m },
                    { 29, "Charming garden-style hotel.", 4, "Amon Hotel", 3m },
                    { 30, "Boutique hotel with tranquil setting.", 4, "Hotel Sheherazade", 4m },
                    { 31, "Iconic 5-star hotel on the Nile.", 5, "Sofitel Legend Old Cataract", 5m },
                    { 32, "Island hotel with panoramic views.", 5, "Mövenpick Resort Aswan", 5m },
                    { 33, "Hotel on an island in the Nile.", 5, "Pyramisa Isis Island Aswan", 4m },
                    { 34, "Hotel near Nubian Museum.", 5, "Basma Hotel Aswan", 4m },
                    { 35, "Modern mid-range option in city center.", 5, "Citymax Hotel Aswan", 4m },
                    { 36, "Traditional Nubian-style guesthouse.", 5, "Nubian Dream", 3m },
                    { 37, "Colorful houses by the Nile.", 5, "Anakato Nubian Houses", 4m },
                    { 38, "Comfortable hotel with pool.", 5, "Obelisk Nile Hotel", 3m },
                    { 39, "Nile-side hotel with large balconies.", 5, "Tolip Aswan Hotel", 4m },
                    { 40, "Guesthouse in Nubian village.", 5, "Nubian Holiday House Aswan", 3m },
                    { 41, "Luxury hotel at San Stefano.", 3, "Four Seasons Hotel Alexandria", 5m },
                    { 42, "Upscale seafront hotel.", 3, "Hilton Alexandria Corniche", 5m },
                    { 43, "Hotel overlooking the Mediterranean.", 3, "Sheraton Montazah Hotel", 4m },
                    { 44, "Historic hotel in downtown Alexandria.", 3, "Steigenberger Cecil Hotel", 4m },
                    { 45, "Boutique heritage hotel.", 3, "Paradise Inn Le Metropole", 4m },
                    { 46, "Elegant seafront accommodation.", 3, "Windsor Palace Hotel", 4m },
                    { 47, "Seaview rooms near Stanley Bridge.", 3, "Romance Alexandria Corniche", 4m },
                    { 48, "Classic hotel near Sidi Gaber.", 3, "Plaza Hotel Alexandria", 4m },
                    { 49, "Modern mid-range hotel.", 3, "Cherry Maryski Hotel", 3m },
                    { 50, "Simple hotel in city center.", 3, "Downtown Hotel Alexandria", 3m },
                    { 51, "Elegant beachfront resort offering Red Sea views.", 24, "Mirabel Beach Resort", 5m },
                    { 52, "Luxury resort featuring private beach and wellness spa.", 24, "Jaz Marina Resort & Spa", 5m },
                    { 53, "Family-friendly resort inspired by ancient Egyptian design.", 24, "Cleopatra Valley Resort", 4m },
                    { 54, "Relaxed resort with beachfront dining and pools.", 24, "Riviera Beach Resort", 4m },
                    { 55, "Cozy resort ideal for families near the beach.", 24, "Ahlan Beach Resort", 4m },
                    { 56, "Boutique hotel offering sea view suites.", 24, "Mena House Matrouh", 4m },
                    { 57, "Upscale island resort with private beach.", 24, "Marriott Palm Island Resort", 5m },
                    { 58, "Beach resort with family entertainment.", 24, "Hayat Beach Resort", 4m },
                    { 59, "Modern resort near popular attractions.", 24, "Astra Beach Resort", 4m },
                    { 60, "Beachfront property with leisure activities.", 24, "Amwaj Beach Resort", 4m },
                    { 61, "Luxury resort with private villas and pristine beaches.", 7, "The Oberoi Beach Resort", 5m },
                    { 62, "Five-star resort with stunning Red Sea views.", 7, "Four Seasons Resort Hurghada", 5m },
                    { 63, "Modern hotel with comfortable rooms and great service.", 7, "Centro Courtyard by Marriott", 4m },
                    { 64, "All-inclusive resort with huge waterpark.", 7, "Jaz Aquaviva", 5m },
                    { 65, "Premium resort with multiple pools and fine dining.", 7, "Hyatt Regency Hurghada", 5m },
                    { 66, "Iconic hotel on the Red Sea coast.", 7, "Sheraton Hurghada Resort", 4m },
                    { 67, "Charming resort with family-friendly atmosphere.", 7, "Daw Beach Resort", 4m },
                    { 68, "Relaxing stay in the heart of El Gouna.", 7, "Astra El Gouna Resort", 4m },
                    { 69, "Seaside resort offering diving and snorkeling activities.", 7, "Discovery Resort", 4m },
                    { 70, "Lively resort with entertainment and dining options.", 7, "Magic Life Resort", 4m },
                    { 71, "Luxury resort on the Red Sea with private beach and spa.", 6, "Four Seasons Resort Sharm El Sheikh", 5m },
                    { 72, "Upscale resort with multiple restaurants and pools.", 6, "Savoy Sharm El Sheikh", 5m },
                    { 73, "Beachfront resort near Naama Bay.", 6, "Fayrouz Resort Beach Resort by Marriott", 5m },
                    { 74, "Five-star resort with scenic Red Sea views.", 6, "Hyatt Regency Sharm El Sheikh", 5m },
                    { 75, "Comfortable hotel close to beaches and diving spots.", 6, "Xterior Dolphin Hotel", 4m },
                    { 76, "Resort famous for diving and relaxation.", 6, "Paradise Resort & Spa - Blue Diving", 4m },
                    { 77, "Stylish hotel with rooftop pool and spa.", 6, "IL Mercato Hotel & Spa", 4m },
                    { 78, "Elegant resort offering sea views and fine dining.", 6, "Stella Di Mare Beach Hotel & Spa", 5m },
                    { 79, "Family-friendly all-inclusive resort on the Red Sea.", 6, "Seagull All-Inclusive Beach Resort", 4m },
                    { 80, "Modern hotel with excellent amenities and comfort.", 6, "Royal Seasons Hotel", 4m }
                });

            migrationBuilder.InsertData(
                table: "LandMarks",
                columns: new[] { "Id", "Description", "DestinationId", "Entry_Fee", "Name" },
                values: new object[,]
                {
                    { 1, "The Egyptian Museum in Cairo is a treasure trove of ancient Egyptian history, housing thousands of artifacts that tell the story of one of the world’s greatest civilizations. From the golden mask of Tutankhamun to royal mummies, it offers visitors an unforgettable journey through time.", 1, 100m, "Egyptian Museum" },
                    { 2, "The Cairo Tower rises proudly above the capital, offering breathtaking panoramic views of Cairo and the Nile River. Built in the 1960s, this iconic landmark reflects Egypt’s modern era while honoring its rich heritage through unique lotus-inspired design.", 1, 70m, "Cairo Tower" },
                    { 3, "Founded in 970 AD, Al-Azhar Mosque is one of the oldest universities and a spiritual beacon in the Islamic world. With its magnificent minarets and elegant courtyards, it stands as a symbol of Egypt’s religious devotion and centuries-old scholarship.", 1, 0m, "Al-Azhar Mosque" },
                    { 4, "Khan El Khalili is Cairo’s most famous bazaar, a lively maze of narrow alleys filled with traditional crafts, gold, perfumes, and spices. Established in the 14th century, it captures the spirit of old Cairo and remains a must-visit for anyone seeking authentic Egyptian culture.", 1, 0m, "Khan El Khalili" },
                    { 5, "The Citadel of Saladin, built in the 12th century on Mokattam Hill, once served as a powerful fortress protecting Cairo. Today, it stands as a magnificent historical site featuring grand mosques, museums, and panoramic views over the city.", 1, 60m, "Citadel of Saladin" },
                    { 6, "The Giza Pyramids are timeless symbols of Egypt, built over 4,500 years ago to honor the pharaohs. As one of the Seven Wonders of the Ancient World, they continue to amaze visitors with their size, mystery, and architectural perfection.", 2, 200m, "Giza Pyramids" },
                    { 7, "The Great Sphinx guards the Giza Plateau with the body of a lion and the face of a pharaoh, symbolizing strength and wisdom. This ancient monument has inspired awe for thousands of years, standing as one of Egypt’s most enduring icons.", 2, 120m, "Great Sphinx" },
                    { 8, "The Step Pyramid of Saqqara, built for King Djoser in the 27th century BC, is the world’s first stone pyramid. It marks the dawn of Egypt’s architectural genius and offers visitors a glimpse into the early development of pyramid construction.", 2, 150m, "Saqqara Step Pyramid" },
                    { 9, "The Memphis Open-Air Museum lies in Egypt’s ancient capital, showcasing colossal statues, sphinxes, and relics from the Old Kingdom. Visitors can wander among these masterpieces and experience the grandeur of Egypt’s earliest dynasties.", 2, 50m, "Memphis Open-Air Museum" },
                    { 10, "The Dahshur Pyramids, including the Bent and Red Pyramids, showcase the evolution of ancient Egyptian engineering. These lesser-known treasures offer a peaceful and historically rich experience away from the crowds of Giza.", 2, 80m, "Dahshur Pyramids" },
                    { 11, "The Solar Boat Museum in Giza houses the ancient wooden boat of Pharaoh Khufu, discovered beside the Great Pyramid. This beautifully preserved vessel reveals the brilliance of ancient Egyptian craftsmanship and their spiritual beliefs about the afterlife.", 2, 60m, "Solar Boat Museum" },
                    { 12, "The Bibliotheca Alexandrina stands as a modern revival of the ancient Library of Alexandria, symbolizing knowledge, culture, and innovation. With its futuristic architecture and vast collections, it celebrates Egypt’s enduring legacy as a center of learning.", 3, 80m, "Bibliotheca Alexandrina" },
                    { 13, "The Qaitbay Citadel, built in the 15th century on the ruins of the ancient Lighthouse of Alexandria, was a strategic fortress protecting Egypt’s coast. Today, it offers stunning sea views and a deep connection to Alexandria’s maritime history.", 3, 50m, "Qaitbay Citadel" },
                    { 14, "The Montaza Palace Gardens combine royal elegance with natural beauty along Alexandria’s Mediterranean shore. Once a royal retreat, the palace and its lush gardens now offer visitors a peaceful escape surrounded by history and charm.", 3, 25m, "Montaza Palace Gardens" },
                    { 15, "The Alexandria National Museum showcases Egypt’s history through artifacts spanning Pharaonic, Greek, Roman, and Islamic eras. Located in a former Italian-style palace, it tells the story of Alexandria’s evolution as a crossroads of civilizations.", 3, 50m, "Alexandria National Museum" },
                    { 16, "Pompey's Pillar is one of Alexandria’s most iconic monuments, standing tall since the Roman era. This massive granite column, built to honor Emperor Diocletian, symbolizes the city’s ancient grandeur and architectural brilliance.", 3, 40m, "Pompey's Pillar" },
                    { 17, "Stanley Bridge is a modern architectural gem linking Alexandria’s Corniche with the Mediterranean. Its elegant design and coastal views make it both a scenic attraction and a symbol of the city’s blend of history and modernity.", 3, 0m, "Stanley Bridge" },
                    { 18, "The Karnak Temple in Luxor is one of the largest religious complexes ever built, dedicated to the god Amun-Ra. Its towering columns, statues, and sacred lakes reveal the grandeur of ancient Egyptian worship and architectural mastery.", 4, 150m, "Karnak Temple" },
                    { 19, "Luxor Temple, located on the east bank of the Nile, was dedicated to the rejuvenation of kingship. Illuminated beautifully at night, it stands as a timeless monument linking Egypt’s glorious past with its vibrant present.", 4, 100m, "Luxor Temple" },
                    { 20, "The Valley of the Kings in Luxor is the burial site of Egypt’s most famous pharaohs, including Tutankhamun. Hidden in desert cliffs, its richly decorated tombs reveal the art, beliefs, and mysteries of the afterlife in ancient Egypt.", 4, 240m, "Valley of the Kings" },
                    { 21, "The Temple of Hatshepsut at Deir el-Bahari is a masterpiece of ancient Egyptian architecture, built for Egypt’s first female pharaoh. Its terraces blend harmoniously with the surrounding cliffs, symbolizing power and divine harmony.", 4, 140m, "Hatshepsut Temple" },
                    { 22, "The Colossi of Memnon are two massive stone statues guarding the entrance to Amenhotep III’s mortuary temple. Standing tall for over 3,000 years, they continue to awe visitors with their scale and silent majesty.", 4, 0m, "Colossi of Memnon" },
                    { 23, "The Luxor Museum displays a carefully curated collection of artifacts from Thebes, including statues, jewelry, and mummies. It offers a refined and intimate look into the artistry and daily life of ancient Egypt.", 4, 100m, "Luxor Museum" },
                    { 24, "The Temple of Philae, dedicated to the goddess Isis, is one of Egypt’s most enchanting monuments. Rescued from flooding during the construction of the Aswan High Dam, it remains a symbol of love, faith, and ancient beauty.", 5, 150m, "Philae Temple" },
                    { 25, "The Aswan High Dam is one of Egypt’s greatest modern achievements, controlling the Nile’s floods and providing hydroelectric power. It represents Egypt’s journey from ancient civilization to modern nationhood.", 5, 30m, "Aswan High Dam" },
                    { 26, "The Nubian Museum in Aswan celebrates the rich heritage of Nubia through artifacts, sculptures, and cultural exhibits. It preserves the story of a people deeply connected to the Nile and the roots of ancient African civilization.", 5, 100m, "Nubian Museum" },
                    { 27, "The Unfinished Obelisk in Aswan reveals how ancient Egyptians carved their massive monuments from granite quarries. Left incomplete due to cracks, it offers a fascinating glimpse into ancient engineering techniques.", 5, 60m, "Unfinished Obelisk" },
                    { 28, "Elephantine Island, located in the Nile near Aswan, was once a vital trading center and home to temples of Khnum and Satis. Today, it offers serene landscapes, Nubian villages, and archaeological remains that link Egypt’s past and present.", 5, 50m, "Elephantine Island" },
                    { 29, "The Abu Simbel Temples, carved into solid rock by Ramses II, are among Egypt’s most awe-inspiring monuments. Relocated to avoid flooding by the Aswan High Dam, they remain a testament to ancient power and modern preservation.", 5, 260m, "Abu Simbel Temples" },
                    { 30, "Ras Mohammed National Park, located at the southern tip of Sinai, is a paradise for divers and nature lovers. Known for its coral reefs, marine life, and crystal-clear waters, it showcases Egypt’s natural beauty beyond its ancient monuments.", 6, 200m, "Ras Mohammed National Park" },
                    { 31, "Naama Bay is the vibrant heart of Sharm El Sheikh, known for its golden beaches, lively nightlife, and clear Red Sea waters. It’s a hub for tourists seeking both relaxation and adventure, blending modern comfort with the natural beauty of Sinai.", 6, 0m, "Naama Bay" },
                    { 32, "SOHO Square in Sharm El Sheikh offers a world-class entertainment experience with restaurants, shops, ice skating, and live shows. It combines luxury and leisure, making it a must-visit destination for modern travelers in Egypt.", 6, 0m, "SOHO Square" },
                    { 33, "The Old Market of Sharm El Sheikh is a bustling area filled with traditional shops, spices, and souvenirs. With its authentic atmosphere and vibrant energy, it gives visitors a glimpse into local Egyptian culture and daily life.", 6, 0m, "Old Market" },
                    { 34, "Shark’s Bay is a tranquil paradise in Sharm El Sheikh, famous for its coral reefs and luxurious resorts. The bay attracts divers and snorkelers from around the world to explore its colorful underwater life.", 6, 0m, "Shark's Bay" },
                    { 35, "Saint Catherine Monastery, located at the foot of Mount Sinai, is one of the oldest Christian monasteries in the world. Built in the 6th century, it houses priceless icons and manuscripts, symbolizing peace and faith across centuries.", 6, 120m, "Saint Catherine Monastery" },
                    { 36, "Giftun Island, off the coast of Hurghada, is a tropical escape known for its soft white sands and crystal-clear waters. It’s a haven for snorkeling, diving, and relaxing amid the stunning beauty of the Red Sea.", 7, 150m, "Giftun Island" },
                    { 37, "Hurghada Marina is a modern waterfront promenade offering restaurants, cafes, and stunning views of the Red Sea. It perfectly blends elegance with the laid-back charm of Egypt’s famous resort city.", 7, 0m, "Hurghada Marina" },
                    { 38, "El Dahar Old Town in Hurghada is the city’s historic heart, filled with local markets, mosques, and authentic Egyptian flavor. Visitors can experience traditional life away from the modern resorts.", 7, 0m, "El Dahar Old Town" },
                    { 39, "Sand City Hurghada is Egypt’s only open-air sand sculpture museum, showcasing incredible artworks made entirely of sand. It combines creativity, culture, and fun, offering a unique experience for visitors of all ages.", 7, 100m, "Sand City Hurghada" },
                    { 40, "The Hurghada Grand Aquarium takes visitors on a journey through marine life, from coral reefs to jungle habitats. It promotes awareness of Egypt’s underwater ecosystems while offering an exciting and educational experience.", 7, 180m, "Hurghada Grand Aquarium" },
                    { 41, "Makadi Water World is one of Egypt’s largest water parks, featuring thrilling slides and pools for all ages. Surrounded by resorts, it offers a refreshing adventure and family-friendly entertainment by the Red Sea.", 7, 250m, "Makadi Water World" },
                    { 42, "Wadi El Rayan Waterfalls in Fayoum are Egypt’s only waterfalls, formed by natural lakes connected through the desert. The area’s serene beauty and unique landscape make it a popular eco-tourism destination.", 8, 50m, "Wadi El Rayan Waterfalls" },
                    { 43, "Wadi El Hitan, or the Valley of the Whales, is a UNESCO World Heritage Site showcasing fossils of ancient whales that lived millions of years ago. It’s a fascinating window into Earth’s evolutionary history and Egypt’s prehistoric past.", 8, 100m, "Wadi El Hitan" },
                    { 44, "Qarun Lake in Fayoum is one of the oldest natural lakes in the world, surrounded by stunning desert scenery. It attracts birdwatchers and nature lovers, offering a peaceful retreat with a touch of history and mythology.", 8, 0m, "Qarun Lake" },
                    { 45, "Tunis Village in Fayoum is a charming artistic community known for its handmade pottery and traditional crafts. Overlooking Qarun Lake, it blends creativity, rural life, and natural beauty in perfect harmony.", 8, 0m, "Tunis Village" },
                    { 46, "Kom Oshim Museum displays artifacts from the ancient city of Karanis, reflecting daily life in Greco-Roman Egypt. It provides insight into Fayoum’s rich archaeological and historical heritage.", 8, 30m, "Kom Oshim Museum" },
                    { 47, "Madinet Madi Temple in Fayoum dates back to the Middle Kingdom and is dedicated to the deities Sobek and Renenutet. Hidden in the desert, it’s one of Egypt’s best-preserved temples and a hidden gem for history lovers.", 8, 40m, "Madinet Madi Temple" },
                    { 48, "Mount Sinai, also known as Jebel Musa, is a sacred mountain revered in the three major religions. The challenging climb to its summit rewards visitors with breathtaking sunrise views and a profound spiritual experience.", 9, 120m, "Mount Sinai" },
                    { 49, "Saint Catherine’s Monastery, nestled in the Sinai Mountains, is a UNESCO World Heritage Site known for its ancient library and sacred Burning Bush. It stands as a symbol of faith, peace, and history.", 9, 80m, "Saint Catherine’s Monastery" },
                    { 50, "The Colored Canyon in Sinai is a natural wonder formed by layers of sandstone in vivid shades of red, yellow, and gold. Its winding paths and stunning formations make it a favorite destination for adventure seekers and nature enthusiasts.", 9, 100m, "Colored Canyon" },
                    { 51, "The Blue Hole in Dahab is one of the world’s most famous diving sites, known for its deep blue waters and stunning coral formations. It attracts divers seeking adventure and the chance to explore Egypt’s breathtaking marine life.", 9, 50m, "Blue Hole Dahab" },
                    { 52, "Abu Galum Reserve, located between Dahab and Nuweiba, is a protected area of mountains, desert, and coral reefs. It offers a rare mix of adventure and tranquility, showcasing Sinai’s natural beauty and Bedouin culture.", 9, 70m, "Abu Galum Reserve" },
                    { 53, "Nuweiba Castle, built during the Ottoman era, once served as a coastal fortress protecting trade routes. Overlooking the Red Sea, its ruins remind visitors of the region’s strategic and historical importance.", 9, 30m, "Nuweiba Castle" },
                    { 54, "Abu Dabbab Bay in Marsa Alam is a paradise for snorkelers and divers, home to sea turtles and dugongs. Its shallow, clear waters make it one of Egypt’s most beloved natural beaches.", 10, 50m, "Abu Dabbab Bay" },
                    { 55, "Sataya Dolphin Reef, also known as Dolphin House, is a coral reef lagoon in the Red Sea where wild dolphins swim freely. Visitors can snorkel alongside these graceful creatures in one of Egypt’s most magical natural experiences.", 10, 200m, "Sataya Dolphin Reef" },
                    { 56, "El Qulan Mangrove Forest in Marsa Alam is a unique coastal ecosystem where mangrove trees grow in saltwater. It’s a peaceful, scenic spot that highlights the ecological richness of Egypt’s Red Sea region.", 10, 30m, "El Qulan Mangrove Forest" },
                    { 57, "Wadi El Gemal National Park in Marsa Alam covers both desert and sea, offering incredible biodiversity and ancient ruins. It’s a haven for eco-tourism and history lovers alike.", 10, 100m, "Wadi El Gemal National Park" },
                    { 58, "Port Ghalib Marina is a luxurious gateway to the Red Sea, featuring yachts, resorts, and vibrant nightlife. It’s a modern resort city that blends Egyptian hospitality with international elegance.", 10, 0m, "Port Ghalib Marina" },
                    { 59, "Samadai Dolphin House, near Marsa Alam, is a natural reef shaped like a horseshoe where spinner dolphins gather. It’s a protected marine sanctuary perfect for sustainable tourism and underwater exploration.", 10, 150m, "Samadai Dolphin House" },
                    { 60, "The Blue Hole in Marsa Alam, less known than Dahab’s, offers divers mesmerizing coral walls and crystal-clear waters. It’s a hidden gem for underwater adventurers.", 19, 50m, "Blue Hole" },
                    { 61, "Lighthouse Reef in Dahab is a popular dive and snorkeling site known for its calm waters and rich marine life. It’s ideal for both beginners and experienced divers exploring the Red Sea.", 19, 0m, "Lighthouse Reef" },
                    { 62, "Eel Garden in Dahab is famous for its colonies of garden eels that rise from the sandy seabed. It offers a surreal underwater scene and a peaceful diving experience.", 19, 0m, "Eel Garden" },
                    { 63, "Three Pools in Dahab is a natural series of shallow lagoons surrounded by coral reefs. Its crystal-clear waters and colorful marine life make it a perfect spot for snorkeling and relaxation.", 19, 40m, "Three Pools" },
                    { 64, "Wadi Gnai in Dahab is a stunning desert valley surrounded by mountains, ideal for hiking, rock climbing, and off-road adventures. It showcases the serene beauty of Sinai’s landscapes.", 19, 20m, "Wadi Gnai" },
                    { 65, "Laguna Beach in Dahab is a wide sandy bay with turquoise waters and gentle waves. It’s a favorite for windsurfing, kitesurfing, and peaceful seaside retreats.", 19, 0m, "Laguna Beach" },
                    { 66, "The Suez Canal House, located at the canal’s entrance, served as the residence for engineers during the canal’s construction. It stands as a historic reminder of Egypt’s engineering triumph and global trade legacy.", 11, 0m, "Suez Canal House" },
                    { 67, "The Suez National Museum tells the story of Egypt’s connection between continents, featuring exhibits about the Suez Canal’s history and the region’s cultural heritage.", 11, 40m, "Suez National Museum" },
                    { 68, "Ataqa Mountain near Suez offers panoramic views of the Red Sea and the Gulf of Suez. Its rugged beauty and ancient geological formations make it a fascinating destination for adventurers.", 11, 0m, "Ataqa Mountain" },
                    { 69, "The Ismailia Museum holds a remarkable collection of artifacts discovered during the construction of the Suez Canal. It highlights the area’s Pharaonic and Greco-Roman heritage.", 12, 30m, "Ismailia Museum" },
                    { 70, "Temsah Lake in Ismailia is a tranquil freshwater lake along the Suez Canal, offering scenic views and recreational activities for locals and visitors alike.", 12, 0m, "Temsah Lake" },
                    { 71, "De Lesseps House in Port Said was once home to Ferdinand de Lesseps, the visionary behind the Suez Canal. The historic building symbolizes Egypt’s role in connecting the world through maritime trade.", 12, 20m, "De Lesseps House" },
                    { 72, "The Port Said Lighthouse is one of the oldest concrete lighthouses in the world, guiding ships entering the Suez Canal since the 19th century. It’s a landmark of maritime history and innovation.", 13, 0m, "Port Said Lighthouse" },
                    { 73, "The Port Said National Museum showcases Egypt’s diverse history, from ancient artifacts to the modern Suez Canal era. It reflects the city’s unique position as a bridge between cultures.", 13, 40m, "Port Said National Museum" },
                    { 74, "The Ferdinand de Lesseps Statue once stood proudly in Port Said, commemorating the man behind the Suez Canal project. Though removed, it remains a symbol of the canal’s global significance.", 13, 0m, "Ferdinand de Lesseps Statue" },
                    { 75, "Cleopatra Spring in Siwa Oasis is a natural pool where legend says Queen Cleopatra once bathed. Surrounded by palm trees and ancient ruins, it’s a serene and refreshing desert escape.", 23, 20m, "Cleopatra Spring" },
                    { 76, "The Temple of the Oracle in Siwa is an ancient sanctuary dedicated to Amun, where Alexander the Great was declared son of the god. It remains one of Egypt’s most mysterious and sacred sites.", 23, 30m, "Temple of the Oracle" },
                    { 77, "Shali Fortress, built from kershef (mud and salt), is the ancient heart of Siwa Oasis. Though partially in ruins, it still dominates the skyline and reflects Siwa’s unique desert architecture.", 23, 10m, "Shali Fortress" },
                    { 78, "Fatnas Island, surrounded by palm trees and salt lakes in Siwa Oasis, is a peaceful paradise for watching desert sunsets. It offers stunning natural views and deep serenity.", 23, 20m, "Fatnas Island" },
                    { 79, "The Great Sand Sea stretches between Egypt and Libya, forming one of the world’s largest sand dune fields. Its endless golden waves attract adventurers seeking a true desert experience.", 23, 0m, "Great Sand Sea" },
                    { 80, "The Mountain of the Dead in Siwa Oasis is an ancient necropolis filled with tombs from the Pharaonic, Greek, and Roman periods. It offers a fascinating journey into Siwa’s long and layered history.", 23, 40m, "Mountain of the Dead" },
                    { 81, "Cleopatra Beach in Marsa Matrouh is famous for its crystal-clear turquoise waters and smooth white sands. Legend says Queen Cleopatra once swam here, making it both a natural paradise and a place of historical romance.", 24, 0m, "Cleopatra Beach" },
                    { 82, "The Marsa Matrouh Corniche stretches along the city’s coastline, offering breathtaking views of the Mediterranean Sea. It’s the perfect place for evening walks, local cuisine, and experiencing the charm of Egypt’s north coast.", 24, 0m, "Marsaa Matrouh Corniche" },
                    { 83, "Al Aghla Beach in Marsa Matrouh is known for its calm waves, golden sand, and clear waters. It provides a relaxing escape for families and travelers seeking tranquility and natural beauty.", 24, 0m, "Al Aghla Beach" },
                    { 84, "The Matrouh War Museum showcases the history of World War II battles that took place in the Western Desert. It preserves the memory of soldiers and reveals the strategic importance of Egypt’s northwestern region.", 24, 30m, "Matrouh War Museum" },
                    { 85, "The Rommel Museum, located in a cave overlooking the sea, is dedicated to German Field Marshal Erwin Rommel. It highlights the events of World War II in North Africa and offers visitors a unique historical perspective.", 24, 40m, "Rommel Museum" },
                    { 86, "The Siwa-Matrouh Desert Area offers a breathtaking blend of golden dunes, salt lakes, and ancient oases. It’s a land of adventure and mystery where history, nature, and Bedouin traditions meet under the endless desert sky.", 24, 50m, "Siwa-Matrouh Desert Area" }
                });

            migrationBuilder.InsertData(
                table: "TripPackages",
                columns: new[] { "Id", "Description", "DestinationId", "PriceperPerson", "Title", "number_of_Days" },
                values: new object[,]
                {
                    { 1, "Explore the ancient wonders of Cairo including the Egyptian Museum, Cairo Tower, and Khan El Khalili bazaar.", 1, 2500, "Cairo Historical Adventure", 3 },
                    { 2, "Visit the iconic Pyramids of Giza, Great Sphinx, and Saqqara Step Pyramid.", 2, 1800, "Giza Pyramids & Sphinx", 2 },
                    { 3, "Discover Alexandria's Greco-Roman history including Bibliotheca Alexandrina, Qaitbay Citadel, and Pompey's Pillar.", 3, 2300, "Alexandria Heritage Tour", 3 },
                    { 4, "A cultural journey through Luxor’s famous temples and the Valley of the Kings.", 4, 3200, "Luxor Temple Discovery", 4 },
                    { 5, "Enjoy a luxury cruise along the Nile from Aswan to Kom Ombo, visiting Philae Temple and High Dam.", 5, 4000, "Aswan Nile Cruise", 5 },
                    { 6, "Experience world-class diving and snorkeling in the Red Sea with a relaxing resort stay.", 6, 3500, "Sharm El-Sheikh Diving Tour", 4 },
                    { 7, "Relax on the stunning beaches of Hurghada with optional water sports and desert safari.", 7, 2800, "Hurghada Beach Escape", 4 },
                    { 8, "A relaxing eco-trip exploring Wadi El Rayan waterfalls and Qarun Lake.", 8, 2000, "Fayoum Nature Escape", 2 },
                    { 9, "Explore Mount Sinai, Saint Catherine’s Monastery, and the beautiful Colored Canyon.", 9, 3700, "Sinai Adventure Package", 4 },
                    { 10, "Dive into the crystal-clear waters of Marsa Alam to explore colorful marine life and visit Wadi El Gemal National Park.", 10, 4600, "Marsa Alam Coral Reefs Tour", 5 },
                    { 11, "Experience Dahab’s laid-back vibes, camel rides, and Blue Hole diving adventure.", 19, 3700, "Dahab Blue Hole Experience", 4 },
                    { 12, "Visit Suez Canal House, Suez National Museum, and Ataqa Mountain.", 11, 1500, "Suez Historical Tour", 2 },
                    { 13, "Relax by Temsah Lake and visit Ismailia Museum and De Lesseps House.", 12, 1800, "Ismailia Leisure Trip", 2 }
                });

            migrationBuilder.InsertData(
                table: "Activities",
                columns: new[] { "Id", "Name", "TripPackageId", "EndTime", "StartTime" },
                values: new object[,]
                {
                    { 1, "Nile River Cruise", 1, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 2, "Karnak Temple Tour", 1, new TimeSpan(0, 14, 30, 0, 0), new TimeSpan(0, 13, 0, 0, 0) },
                    { 3, "Luxor Market Visit", 1, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 15, 0, 0, 0) },
                    { 4, "Pyramids of Giza Tour", 2, new TimeSpan(0, 11, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0) },
                    { 5, "Sphinx Exploration", 2, new TimeSpan(0, 13, 30, 0, 0), new TimeSpan(0, 11, 30, 0, 0) },
                    { 6, "Egyptian Museum Visit", 2, new TimeSpan(0, 16, 30, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 7, "Alexandria Library Tour", 3, new TimeSpan(0, 11, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 8, "Citadel of Qaitbay Visit", 3, new TimeSpan(0, 13, 30, 0, 0), new TimeSpan(0, 12, 0, 0, 0) },
                    { 9, "Corniche Walk", 3, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 10, "Philae Temple Tour", 4, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 10, 0, 0, 0) },
                    { 11, "Aswan High Dam Visit", 4, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 12, 30, 0, 0) },
                    { 12, "Nubian Village Tour", 4, new TimeSpan(0, 17, 30, 0, 0), new TimeSpan(0, 15, 0, 0, 0) },
                    { 13, "Valley of the Kings", 5, new TimeSpan(0, 10, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 14, "Hatshepsut Temple Visit", 5, new TimeSpan(0, 12, 30, 0, 0), new TimeSpan(0, 10, 30, 0, 0) },
                    { 15, "Felucca Sailing", 5, new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 13, 0, 0, 0) },
                    { 16, "Abu Simbel Excursion", 6, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 15, 30, 0, 0) },
                    { 17, "Aswan Souq Visit", 6, new TimeSpan(0, 10, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 18, "Elephantine Island Boat Ride", 6, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0) },
                    { 19, "Siwa Oasis Safari", 7, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 20, "Salt Lake Visit", 7, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 16, 30, 0, 0) },
                    { 21, "Mountain of the Dead Hike", 7, new TimeSpan(0, 11, 30, 0, 0), new TimeSpan(0, 9, 30, 0, 0) },
                    { 22, "Dahab Snorkeling", 8, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 12, 0, 0, 0) },
                    { 23, "Blue Hole Diving", 8, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 15, 0, 0, 0) },
                    { 24, "Desert Jeep Tour", 8, new TimeSpan(0, 10, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0) },
                    { 25, "Sharm El-Sheikh Boat Trip", 9, new TimeSpan(0, 12, 30, 0, 0), new TimeSpan(0, 10, 30, 0, 0) },
                    { 26, "Ras Mohammed Snorkel", 9, new TimeSpan(0, 15, 30, 0, 0), new TimeSpan(0, 13, 0, 0, 0) },
                    { 27, "Old Market Visit", 9, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 16, 0, 0, 0) },
                    { 28, "Hurghada Glass Boat Tour", 10, new TimeSpan(0, 9, 30, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 29, "Desert Quad Biking", 10, new TimeSpan(0, 11, 30, 0, 0), new TimeSpan(0, 10, 0, 0, 0) },
                    { 30, "Giftun Island Visit", 10, new TimeSpan(0, 13, 30, 0, 0), new TimeSpan(0, 12, 0, 0, 0) },
                    { 31, "Cairo Walking Tour", 11, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 32, "Khan el-Khalili Shopping", 11, new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 16, 30, 0, 0) },
                    { 33, "Dinner on Nile Cruise", 11, new TimeSpan(0, 10, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 34, "Fayoum Wadi El Rayan Tour", 12, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0) },
                    { 35, "Magic Lake Visit", 12, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0) },
                    { 36, "Tunis Village Pottery Workshop", 12, new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 18, 30, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Availability", "Capacity", "HotelId", "Price_per_Night", "Room_Type" },
                values: new object[,]
                {
                    { 1, true, 1, 1, 2500m, "Single Room" },
                    { 2, true, 2, 1, 4000m, "Double Room" },
                    { 3, true, 4, 1, 8000m, "Suite" },
                    { 4, true, 1, 2, 2500m, "Single Room" },
                    { 5, true, 2, 2, 4000m, "Double Room" },
                    { 6, true, 4, 2, 8000m, "Suite" },
                    { 7, true, 1, 3, 2500m, "Single Room" },
                    { 8, true, 2, 3, 4000m, "Double Room" },
                    { 9, true, 4, 3, 8000m, "Suite" },
                    { 10, true, 1, 4, 2500m, "Single Room" },
                    { 11, true, 2, 4, 4000m, "Double Room" },
                    { 12, true, 4, 4, 8000m, "Suite" },
                    { 13, true, 1, 5, 2500m, "Single Room" },
                    { 14, true, 2, 5, 4000m, "Double Room" },
                    { 15, true, 4, 5, 8000m, "Suite" },
                    { 16, true, 1, 6, 2500m, "Single Room" },
                    { 17, true, 2, 6, 4000m, "Double Room" },
                    { 18, true, 4, 6, 8000m, "Suite" },
                    { 19, true, 1, 7, 2500m, "Single Room" },
                    { 20, true, 2, 7, 4000m, "Double Room" },
                    { 21, true, 4, 7, 8000m, "Suite" },
                    { 22, true, 1, 8, 2500m, "Single Room" },
                    { 23, true, 2, 8, 4000m, "Double Room" },
                    { 24, true, 4, 8, 8000m, "Suite" },
                    { 25, true, 1, 9, 2500m, "Single Room" },
                    { 26, true, 2, 9, 4000m, "Double Room" },
                    { 27, true, 4, 9, 8000m, "Suite" },
                    { 28, true, 1, 10, 2500m, "Single Room" },
                    { 29, true, 2, 10, 4000m, "Double Room" },
                    { 30, true, 4, 10, 8000m, "Suite" },
                    { 31, true, 1, 11, 1500m, "Single Room" },
                    { 32, true, 2, 11, 2500m, "Double Room" },
                    { 33, true, 4, 11, 5000m, "Suite" },
                    { 34, true, 1, 12, 1500m, "Single Room" },
                    { 35, true, 2, 12, 2500m, "Double Room" },
                    { 36, true, 4, 12, 5000m, "Suite" },
                    { 37, true, 1, 13, 1500m, "Single Room" },
                    { 38, true, 2, 13, 2500m, "Double Room" },
                    { 39, true, 4, 13, 5000m, "Suite" },
                    { 40, true, 1, 14, 1500m, "Single Room" },
                    { 41, true, 2, 14, 2500m, "Double Room" },
                    { 42, true, 4, 14, 5000m, "Suite" },
                    { 43, true, 1, 15, 1500m, "Single Room" },
                    { 44, true, 2, 15, 2500m, "Double Room" },
                    { 45, true, 4, 15, 5000m, "Suite" },
                    { 46, true, 1, 16, 1500m, "Single Room" },
                    { 47, true, 2, 16, 2500m, "Double Room" },
                    { 48, true, 4, 16, 5000m, "Suite" },
                    { 49, true, 1, 17, 1500m, "Single Room" },
                    { 50, true, 2, 17, 2500m, "Double Room" },
                    { 51, true, 4, 17, 5000m, "Suite" },
                    { 52, true, 1, 18, 1500m, "Single Room" },
                    { 53, true, 2, 18, 2500m, "Double Room" },
                    { 54, true, 4, 18, 5000m, "Suite" },
                    { 55, true, 1, 19, 1500m, "Single Room" },
                    { 56, true, 2, 19, 2500m, "Double Room" },
                    { 57, true, 4, 19, 5000m, "Suite" },
                    { 58, true, 1, 20, 1500m, "Single Room" },
                    { 59, true, 2, 20, 2500m, "Double Room" },
                    { 60, true, 4, 20, 5000m, "Suite" },
                    { 61, true, 1, 21, 1500m, "Single Room" },
                    { 62, true, 2, 21, 2500m, "Double Room" },
                    { 63, true, 4, 21, 5000m, "Suite" },
                    { 64, true, 1, 22, 1500m, "Single Room" },
                    { 65, true, 2, 22, 2500m, "Double Room" },
                    { 66, true, 4, 22, 5000m, "Suite" },
                    { 67, true, 1, 23, 1500m, "Single Room" },
                    { 68, true, 2, 23, 2500m, "Double Room" },
                    { 69, true, 4, 23, 5000m, "Suite" },
                    { 70, true, 1, 24, 1500m, "Single Room" },
                    { 71, true, 2, 24, 2500m, "Double Room" },
                    { 72, true, 4, 24, 5000m, "Suite" },
                    { 73, true, 1, 25, 1500m, "Single Room" },
                    { 74, true, 2, 25, 2500m, "Double Room" },
                    { 75, true, 4, 25, 5000m, "Suite" },
                    { 76, true, 1, 26, 1500m, "Single Room" },
                    { 77, true, 2, 26, 2500m, "Double Room" },
                    { 78, true, 4, 26, 5000m, "Suite" },
                    { 79, true, 1, 27, 1500m, "Single Room" },
                    { 80, true, 2, 27, 2500m, "Double Room" },
                    { 81, true, 4, 27, 5000m, "Suite" },
                    { 82, true, 1, 28, 1500m, "Single Room" },
                    { 83, true, 2, 28, 2500m, "Double Room" },
                    { 84, true, 4, 28, 5000m, "Suite" },
                    { 85, true, 1, 29, 1500m, "Single Room" },
                    { 86, true, 2, 29, 2500m, "Double Room" },
                    { 87, true, 4, 29, 5000m, "Suite" },
                    { 88, true, 1, 30, 1500m, "Single Room" },
                    { 89, true, 2, 30, 2500m, "Double Room" },
                    { 90, true, 4, 30, 5000m, "Suite" },
                    { 91, true, 1, 31, 1500m, "Single Room" },
                    { 92, true, 2, 31, 2500m, "Double Room" },
                    { 93, true, 4, 31, 5000m, "Suite" },
                    { 94, true, 1, 32, 1500m, "Single Room" },
                    { 95, true, 2, 32, 2500m, "Double Room" },
                    { 96, true, 4, 32, 5000m, "Suite" },
                    { 97, true, 1, 33, 1500m, "Single Room" },
                    { 98, true, 2, 33, 2500m, "Double Room" },
                    { 99, true, 4, 33, 5000m, "Suite" },
                    { 100, true, 1, 34, 1500m, "Single Room" },
                    { 101, true, 2, 34, 2500m, "Double Room" },
                    { 102, true, 4, 34, 5000m, "Suite" },
                    { 103, true, 1, 35, 1500m, "Single Room" },
                    { 104, true, 2, 35, 2500m, "Double Room" },
                    { 105, true, 4, 35, 5000m, "Suite" },
                    { 106, true, 1, 36, 1500m, "Single Room" },
                    { 107, true, 2, 36, 2500m, "Double Room" },
                    { 108, true, 4, 36, 5000m, "Suite" },
                    { 109, true, 1, 37, 1500m, "Single Room" },
                    { 110, true, 2, 37, 2500m, "Double Room" },
                    { 111, true, 4, 37, 5000m, "Suite" },
                    { 112, true, 1, 38, 1500m, "Single Room" },
                    { 113, true, 2, 38, 2500m, "Double Room" },
                    { 114, true, 4, 38, 5000m, "Suite" },
                    { 115, true, 1, 39, 1500m, "Single Room" },
                    { 116, true, 2, 39, 2500m, "Double Room" },
                    { 117, true, 4, 39, 5000m, "Suite" },
                    { 118, true, 1, 40, 1500m, "Single Room" },
                    { 119, true, 2, 40, 2500m, "Double Room" },
                    { 120, true, 4, 40, 5000m, "Suite" },
                    { 121, true, 1, 41, 1000m, "Single Room" },
                    { 122, true, 2, 41, 1800m, "Double Room" },
                    { 123, true, 4, 41, 3500m, "Suite" },
                    { 124, true, 1, 42, 1000m, "Single Room" },
                    { 125, true, 2, 42, 1800m, "Double Room" },
                    { 126, true, 4, 42, 3500m, "Suite" },
                    { 127, true, 1, 43, 1000m, "Single Room" },
                    { 128, true, 2, 43, 1800m, "Double Room" },
                    { 129, true, 4, 43, 3500m, "Suite" },
                    { 130, true, 1, 44, 1000m, "Single Room" },
                    { 131, true, 2, 44, 1800m, "Double Room" },
                    { 132, true, 4, 44, 3500m, "Suite" },
                    { 133, true, 1, 45, 1000m, "Single Room" },
                    { 134, true, 2, 45, 1800m, "Double Room" },
                    { 135, true, 4, 45, 3500m, "Suite" },
                    { 136, true, 1, 46, 1000m, "Single Room" },
                    { 137, true, 2, 46, 1800m, "Double Room" },
                    { 138, true, 4, 46, 3500m, "Suite" },
                    { 139, true, 1, 47, 1000m, "Single Room" },
                    { 140, true, 2, 47, 1800m, "Double Room" },
                    { 141, true, 4, 47, 3500m, "Suite" },
                    { 142, true, 1, 48, 1000m, "Single Room" },
                    { 143, true, 2, 48, 1800m, "Double Room" },
                    { 144, true, 4, 48, 3500m, "Suite" },
                    { 145, true, 1, 49, 1000m, "Single Room" },
                    { 146, true, 2, 49, 1800m, "Double Room" },
                    { 147, true, 4, 49, 3500m, "Suite" },
                    { 148, true, 1, 50, 1000m, "Single Room" },
                    { 149, true, 2, 50, 1800m, "Double Room" },
                    { 150, true, 4, 50, 3500m, "Suite" },
                    { 151, true, 1, 51, 1000m, "Single Room" },
                    { 152, true, 2, 51, 1800m, "Double Room" },
                    { 153, true, 4, 51, 3500m, "Suite" },
                    { 154, true, 1, 52, 1000m, "Single Room" },
                    { 155, true, 2, 52, 1800m, "Double Room" },
                    { 156, true, 4, 52, 3500m, "Suite" },
                    { 157, true, 1, 53, 1000m, "Single Room" },
                    { 158, true, 2, 53, 1800m, "Double Room" },
                    { 159, true, 4, 53, 3500m, "Suite" },
                    { 160, true, 1, 54, 1000m, "Single Room" },
                    { 161, true, 2, 54, 1800m, "Double Room" },
                    { 162, true, 4, 54, 3500m, "Suite" },
                    { 163, true, 1, 55, 1000m, "Single Room" },
                    { 164, true, 2, 55, 1800m, "Double Room" },
                    { 165, true, 4, 55, 3500m, "Suite" },
                    { 166, true, 1, 56, 1000m, "Single Room" },
                    { 167, true, 2, 56, 1800m, "Double Room" },
                    { 168, true, 4, 56, 3500m, "Suite" },
                    { 169, true, 1, 57, 1000m, "Single Room" },
                    { 170, true, 2, 57, 1800m, "Double Room" },
                    { 171, true, 4, 57, 3500m, "Suite" },
                    { 172, true, 1, 58, 1000m, "Single Room" },
                    { 173, true, 2, 58, 1800m, "Double Room" },
                    { 174, true, 4, 58, 3500m, "Suite" },
                    { 175, true, 1, 59, 1000m, "Single Room" },
                    { 176, true, 2, 59, 1800m, "Double Room" },
                    { 177, true, 4, 59, 3500m, "Suite" },
                    { 178, true, 1, 60, 1000m, "Single Room" },
                    { 179, true, 2, 60, 1800m, "Double Room" },
                    { 180, true, 4, 60, 3500m, "Suite" },
                    { 181, true, 1, 61, 1000m, "Single Room" },
                    { 182, true, 2, 61, 1800m, "Double Room" },
                    { 183, true, 4, 61, 3500m, "Suite" },
                    { 184, true, 1, 62, 1000m, "Single Room" },
                    { 185, true, 2, 62, 1800m, "Double Room" },
                    { 186, true, 4, 62, 3500m, "Suite" },
                    { 187, true, 1, 63, 1000m, "Single Room" },
                    { 188, true, 2, 63, 1800m, "Double Room" },
                    { 189, true, 4, 63, 3500m, "Suite" },
                    { 190, true, 1, 64, 1000m, "Single Room" },
                    { 191, true, 2, 64, 1800m, "Double Room" },
                    { 192, true, 4, 64, 3500m, "Suite" },
                    { 193, true, 1, 65, 1000m, "Single Room" },
                    { 194, true, 2, 65, 1800m, "Double Room" },
                    { 195, true, 4, 65, 3500m, "Suite" },
                    { 196, true, 1, 66, 1000m, "Single Room" },
                    { 197, true, 2, 66, 1800m, "Double Room" },
                    { 198, true, 4, 66, 3500m, "Suite" },
                    { 199, true, 1, 67, 1000m, "Single Room" },
                    { 200, true, 2, 67, 1800m, "Double Room" },
                    { 201, true, 4, 67, 3500m, "Suite" },
                    { 202, true, 1, 68, 1000m, "Single Room" },
                    { 203, true, 2, 68, 1800m, "Double Room" },
                    { 204, true, 4, 68, 3500m, "Suite" },
                    { 205, true, 1, 69, 1000m, "Single Room" },
                    { 206, true, 2, 69, 1800m, "Double Room" },
                    { 207, true, 4, 69, 3500m, "Suite" },
                    { 208, true, 1, 70, 1000m, "Single Room" },
                    { 209, true, 2, 70, 1800m, "Double Room" },
                    { 210, true, 4, 70, 3500m, "Suite" },
                    { 211, true, 1, 71, 2500m, "Single Room" },
                    { 212, true, 2, 71, 4000m, "Double Room" },
                    { 213, true, 4, 71, 8000m, "Suite" },
                    { 214, true, 1, 72, 2500m, "Single Room" },
                    { 215, true, 2, 72, 4000m, "Double Room" },
                    { 216, true, 4, 72, 8000m, "Suite" },
                    { 217, true, 1, 73, 2500m, "Single Room" },
                    { 218, true, 2, 73, 4000m, "Double Room" },
                    { 219, true, 4, 73, 8000m, "Suite" },
                    { 220, true, 1, 74, 2500m, "Single Room" },
                    { 221, true, 2, 74, 4000m, "Double Room" },
                    { 222, true, 4, 74, 8000m, "Suite" },
                    { 223, true, 1, 75, 2500m, "Single Room" },
                    { 224, true, 2, 75, 4000m, "Double Room" },
                    { 225, true, 4, 75, 8000m, "Suite" },
                    { 226, true, 1, 76, 2500m, "Single Room" },
                    { 227, true, 2, 76, 4000m, "Double Room" },
                    { 228, true, 4, 76, 8000m, "Suite" },
                    { 229, true, 1, 77, 2500m, "Single Room" },
                    { 230, true, 2, 77, 4000m, "Double Room" },
                    { 231, true, 4, 77, 8000m, "Suite" },
                    { 232, true, 1, 78, 2500m, "Single Room" },
                    { 233, true, 2, 78, 4000m, "Double Room" },
                    { 234, true, 4, 78, 8000m, "Suite" },
                    { 235, true, 1, 79, 2500m, "Single Room" },
                    { 236, true, 2, 79, 4000m, "Double Room" },
                    { 237, true, 4, 79, 8000m, "Suite" },
                    { 238, true, 1, 80, 2500m, "Single Room" },
                    { 239, true, 2, 80, 4000m, "Double Room" },
                    { 240, true, 4, 80, 8000m, "Suite" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Activities",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TripPackages",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 24);
        }
    }
}
