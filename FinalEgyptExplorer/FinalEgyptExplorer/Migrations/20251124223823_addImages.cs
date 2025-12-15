using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalEgyptExplorer.Migrations
{
    /// <inheritdoc />
    public partial class addImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                keyValue: 60);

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
                keyValue: 65);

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
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "LandMarks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Destinations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Bookings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Pending");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 1,
                column: "Image",
                value: "~/Images/Destinations/CairoCity.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 2,
                column: "Image",
                value: "~/Images/Destinations/CairoCity.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 3,
                column: "Image",
                value: "~/Images/Destinations/pyramid-giza.jpg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 4,
                column: "Image",
                value: "~/Images/Destinations/LuxorCity.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 5,
                column: "Image",
                value: "~/Images/Destinations/Aswan.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 6,
                column: "Image",
                value: "~/Images/Destinations/Sharm.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 7,
                column: "Image",
                value: "~/Images/Destinations/Hurghada.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 8,
                column: "Image",
                value: "~/Images/Destinations/Fayoum.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 9,
                column: "Image",
                value: "~/Images/Destinations/sinai.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 10,
                column: "Image",
                value: "~/Images/Destinations/MarsaAlam.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 11,
                column: "Image",
                value: "~/Images/Destinations/Suez.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 19,
                column: "Image",
                value: "~/Images/Destinations/Dahab.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 23,
                column: "Image",
                value: "~/Images/Destinations/siwa.jpeg");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 24,
                column: "Image",
                value: "~/Images/Destinations/Matrouh.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "The Egyptian Museum in Cairo is a treasure trove of ancient Egyptian history, housing thousands of artifacts that tell the story of one of the world’s greatest civilizations. From the golden mask of Tutankhamun to royal mummies, it offers visitors an unforgettable journey through time.s", "~/Images/Cairo/EgyptionMuseum.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "~/Images/Cairo/CairoTower.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "~/Images/Cairo/Alazhar.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "~/Images/Cairo/KhanKhalili.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "~/Images/Cairo/CitiadelofSalah.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "~/Images/Giza/GizaPyramids.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "~/Images/Giza/GreatSphinx.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "~/Images/Giza/SaqqaraStepPyramid.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "~/Images/Giza/MemphisOpen-AirMuseum.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "~/Images/Giza/DahshurPyramids.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 11,
                column: "ImageUrl",
                value: "~/Images/Giza/SolarBoatMuseum.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 12,
                column: "ImageUrl",
                value: "~/Images/Alex/Bibliotecha.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 13,
                column: "ImageUrl",
                value: "~/Images/Alex/CitadelofQaitbay.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 14,
                column: "ImageUrl",
                value: "~/Images/Alex/MontazaPalacegarden.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 15,
                column: "ImageUrl",
                value: "~/Images/Alex/AlexandriaNationalMuseum.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 16,
                column: "ImageUrl",
                value: "~/Images/Alex/PompeysPillar.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 17,
                column: "ImageUrl",
                value: "~/Images/Alex/StanleybridgeinAlexandria.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 18,
                column: "ImageUrl",
                value: "~/Images/Luxor/KarnakTemple.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 19,
                column: "ImageUrl",
                value: "~/Images/Luxor/LuxorTemple.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 20,
                column: "ImageUrl",
                value: "~/Images/Luxor/ValleyoftheKings.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 21,
                column: "ImageUrl",
                value: "~/Images/Luxor/HatshepsutTemple.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 22,
                column: "ImageUrl",
                value: "~/Images/Luxor/ColossiofMemnon.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 23,
                column: "ImageUrl",
                value: "~/Images/Luxor/LuxorMuseum.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 24,
                column: "ImageUrl",
                value: "~/Images/Aswan/PhilaeTemple.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 25,
                column: "ImageUrl",
                value: "~/Images/Aswan/AswanHighDamNorth.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 26,
                column: "ImageUrl",
                value: "~/Images/Aswan/NubianMuseum.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 27,
                column: "ImageUrl",
                value: "~/Images/Aswan/UnfinishedObeliskinAswan.jpg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 28,
                column: "ImageUrl",
                value: "~/Images/Aswan/Elephantine.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 29,
                column: "ImageUrl",
                value: "~/Images/Aswan/AbuSimbelTemples.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 30,
                column: "ImageUrl",
                value: "~/Images/SharmElshiekh/RasMohammedNationalPark.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 31,
                column: "ImageUrl",
                value: "~/Images/SharmElshiekh/NaamaBay.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 32,
                column: "ImageUrl",
                value: "~/Images/SharmElshiekh/SOHOSquare.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 33,
                column: "ImageUrl",
                value: "~/Images/SharmElshiekh/OldMarket.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 34,
                column: "ImageUrl",
                value: "~/Images/SharmElshiekh/SharksBay.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 35,
                column: "ImageUrl",
                value: "~/Images/SharmElshiekh/SaintCatherineMonastery.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Giftun Island, off the coast of Hurghada...", "~/Images/Hurghada/GiftunIsland.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Hurghada Marina is a modern waterfront promenade...", "~/Images/Hurghada/HurghadaMarina.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "El Dahar Old Town in Hurghada is the city’s historic heart...", "~/Images/Hurghada/ElDaharOldTown.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Sand City Hurghada is Egypt’s only open-air sand sculpture museum...", "~/Images/Hurghada/SandCityHurghada.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "The Hurghada Grand Aquarium takes visitors on a journey through marine life...", "~/Images/Hurghada/HurghadaGrandAquarium.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Makadi Water World is one of Egypt’s largest water parks...", "~/Images/Hurghada/MakadiWaterWorld.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Wadi El Rayan Waterfalls in Fayoum are Egypt’s only waterfalls...", "~/Images/Fayoum/WadiElRayanWaterfalls.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Wadi El Hitan, or the Valley of the Whales...", "~/Images/Fayoum/WadiElHitan.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Qarun Lake in Fayoum is one of the oldest natural lakes...", "~/Images/Fayoum/QarunLake.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Tunis Village in Fayoum is a charming artistic community...", "~/Images/Fayoum/TunisVillage.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Kom Oshim Museum displays artifacts from the ancient city of Karanis...", "~/Images/Fayoum/KomOshimMuseum.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Madinet Madi Temple in Fayoum dates back to the Middle Kingdom...", "~/Images/Fayoum/MadinetMadiTemple.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Mount Sinai, also known as Jebel Musa...", "~/Images/Sinai/MountSinai.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Saint Catherine’s Monastery, nestled in the Sinai Mountains...", "~/Images/Sinai/SaintCatherinesMonastery.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "The Colored Canyon in Sinai is a natural wonder...", "~/Images/Sinai/ColoredCanyon.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "The Blue Hole in Dahab is one of the world’s most famous diving sites...", "~/Images/Sinai/BlueHoleDahab.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Abu Galum Reserve, located between Dahab and Nuweiba...", "~/Images/Sinai/AbuGalumReserve.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Nuweiba Castle, built during the Ottoman era...", "~/Images/Sinai/NuweibaCastle.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Abu Dabbab Bay in Marsa Alam is a paradise for snorkelers...", "~/Images/MarsaAlam/AbuDabbabBay.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Sataya Dolphin Reef, also known as Dolphin House...", "~/Images/MarsaAlam/SatayaDolphinReef.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "El Qulan Mangrove Forest in Marsa Alam is a unique coastal ecosystem...", "~/Images/MarsaAlam/ElQulanMangroveForest.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Wadi El Gemal National Park in Marsa Alam covers both desert and sea...", "~/Images/MarsaAlam/WadiElGemalNationalPark.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Port Ghalib Marina is a luxurious gateway to the Red Sea...", "~/Images/MarsaAlam/PortGhalibMarina.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "Description", "ImageUrl" },
                values: new object[] { "Samadai Dolphin House, near Marsa Alam...", "~/Images/MarsaAlam/SamadaiDolphinHouse.jpeg" });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 61,
                column: "ImageUrl",
                value: "~/Images/Dahab/LighthouseReef.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 64,
                column: "ImageUrl",
                value: "~/Images/Dahab/WadiGnai.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 66,
                column: "ImageUrl",
                value: "~/Images/Suez/SuezCanalHouse.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 67,
                column: "ImageUrl",
                value: "~/Images/Suez/SuezNationalMuseum.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 75,
                column: "ImageUrl",
                value: "~/Images/Siwa/CleopatraSpring.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 76,
                column: "ImageUrl",
                value: "~/Images/Siwa/TempleOfTheOracle.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 77,
                column: "ImageUrl",
                value: "~/Images/Siwa/ShaliFortress.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 78,
                column: "ImageUrl",
                value: "~/Images/Siwa/FatnasIsland.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 79,
                column: "ImageUrl",
                value: "~/Images/Siwa/GreatSandSea.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 80,
                column: "ImageUrl",
                value: "~/Images/Siwa/MountainOfTheDead.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 81,
                column: "ImageUrl",
                value: "~/Images/Matrouh/CleopatraBeach.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 82,
                column: "ImageUrl",
                value: "~/Images/Matrouh/MarsaaMatrouhCorniche.jpeg");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 83,
                column: "ImageUrl",
                value: "~/Images/Matrouh/AlAghlaBeach.jpeg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "LandMarks");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "Destinations");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Bookings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Pending",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.InsertData(
                table: "Destinations",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 12, "Ismailia, known as the ‘City of Beauty and Enchantment,’ sits along the Suez Canal. Its tree-lined streets, lakes, and colonial-era villas give it a peaceful charm. The city is popular for its clean air, greenery, and cultural heritage. Visitors can enjoy boating on Lake Timsah, visit the Ismailia Museum, or attend the annual film festival. Ismailia offers a calm, elegant retreat with a blend of modern comfort and historical significance along Egypt’s most vital waterway.", "Ismailia" },
                    { 13, "Port Said, at the northern gateway of the Suez Canal, is a lively port city rich in history. It features 19th-century architecture, bustling markets, and stunning sea views. Visitors can explore the Maritime Museum, the Suez Canal Authority Building, or take a ferry to Port Fouad. The city’s mix of cultures and maritime spirit gives it a unique character. Port Said stands as a symbol of Egypt’s modern identity, bridging the Mediterranean and the canal with energy and charm.", "Port Said" },
                    { 14, "Minya, in Upper Egypt, is often called the ‘Bride of the Nile’ for its natural beauty and cultural depth. The city is surrounded by archaeological sites like Beni Hassan’s tombs and Tuna El-Gebel. Minya offers scenic Nile views, authentic local markets, and a welcoming community. It’s a place where visitors can experience traditional Egyptian life while exploring ancient treasures. Minya’s charm lies in its blend of history, hospitality, and serenity, making it an undiscovered gem of the Nile Valley.", "Minya" },
                    { 15, "Beni Suef, south of Cairo, is an agricultural heartland known for its peaceful rural charm and historical depth. The area is dotted with ancient ruins from Egypt’s Middle Kingdom and scenic Nile landscapes. Visitors can explore Meidum Pyramid nearby or enjoy boat rides along quiet riverbanks. The city offers a glimpse into authentic Egyptian countryside life, with friendly locals and cultural festivals. Beni Suef’s simplicity and heritage make it a warm, genuine destination for those seeking tranquility and tradition.", "Beni Suef" },
                    { 16, "Assiut is one of Upper Egypt’s oldest cities, blending ancient history with a vibrant modern culture. Once a key trading center, it now serves as an educational and agricultural hub. The city features monasteries, mosques, and archaeological sites, including Meir tombs and Deir El-Muharraq Monastery. Visitors can experience the authentic life of Upper Egypt, surrounded by the Nile’s fertile lands and mountainous horizons. Assiut’s character reflects resilience, heritage, and the heartbeat of Egypt’s southern soul.", "Assiut" },
                    { 17, "Sohag, on the west bank of the Nile, is a serene city steeped in Coptic and Pharaonic history. It’s home to the Red Monastery and White Monastery, masterpieces of early Christian architecture. Visitors can also explore the ancient city of Abydos, one of Egypt’s most sacred sites dedicated to Osiris. Sohag offers a peaceful atmosphere with strong cultural traditions, local crafts, and rural beauty. It’s a destination where spirituality and history blend in a timeless harmony.", "Sohag" },
                    { 18, "Qena, located near Luxor, is best known for the magnificent Dendera Temple Complex dedicated to the goddess Hathor. The city is a cultural and agricultural center with a strong local identity. Visitors can explore pottery workshops, Nile-side cafes, and traditional souks. The temple’s astronomical ceiling and carvings attract archaeologists and travelers alike. Qena combines ancient art, warm hospitality, and the charm of Upper Egypt, making it a meaningful stop for anyone exploring the Nile Valley.", "Qena" },
                    { 20, "Nuweiba, on the Gulf of Aqaba, is a tranquil Red Sea town surrounded by mountains and desert. It’s a haven for campers, divers, and nature lovers. The beaches are quiet and pristine, with cozy huts and clear waters. Nearby, visitors can explore Colored Canyon and Mount Sinai. Nuweiba’s charm lies in its simplicity and serenity, offering a place to disconnect from modern life. It’s perfect for travelers seeking peaceful nature and authentic Bedouin hospitality.", "Nuweiba" },
                    { 21, "Taba, near Egypt’s border with Israel, is a scenic coastal resort with dramatic mountains and clear blue waters. It’s known for its coral reefs, luxurious resorts, and the beautiful Fjord Bay. Visitors can snorkel, dive, or take boat trips to Pharaoh’s Island and its ancient fortress. Taba also serves as a gateway to the Sinai desert and nearby Middle Eastern destinations. With its breathtaking landscapes and quiet beaches, Taba offers both adventure and relaxation at the crossroads of continents.", "Taba" },
                    { 22, "El Alamein, on Egypt’s northern coast, is a city of history and peace. Known for the pivotal World War II battles, it’s home to military museums and cemeteries honoring soldiers from around the world. Beyond history, El Alamein boasts pristine beaches, turquoise seas, and modern resorts. Visitors can relax, explore, and reflect amid a landscape where war once raged but peace now reigns. It’s a place where memory, beauty, and Mediterranean charm unite.", "El Alamein" },
                    { 25, "The New Valley, Egypt’s largest governorate by area, lies in the Western Desert and offers a unique blend of oases, history, and nature. It includes Kharga, Dakhla, and Farafra oases, each rich with temples, dunes, and hot springs. Visitors can explore the Hibis Temple, white desert formations, and local crafts. The New Valley represents Egypt’s untouched beauty and potential for sustainable eco-tourism. It’s a hidden treasure where tranquility and adventure coexist under endless desert skies.", "New Valley" }
                });

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "The Egyptian Museum in Cairo is a treasure trove of ancient Egyptian history, housing thousands of artifacts that tell the story of one of the world’s greatest civilizations. From the golden mask of Tutankhamun to royal mummies, it offers visitors an unforgettable journey through time.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 36,
                column: "Description",
                value: "Giftun Island, off the coast of Hurghada, is a tropical escape known for its soft white sands and crystal-clear waters. It’s a haven for snorkeling, diving, and relaxing amid the stunning beauty of the Red Sea.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 37,
                column: "Description",
                value: "Hurghada Marina is a modern waterfront promenade offering restaurants, cafes, and stunning views of the Red Sea. It perfectly blends elegance with the laid-back charm of Egypt’s famous resort city.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 38,
                column: "Description",
                value: "El Dahar Old Town in Hurghada is the city’s historic heart, filled with local markets, mosques, and authentic Egyptian flavor. Visitors can experience traditional life away from the modern resorts.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 39,
                column: "Description",
                value: "Sand City Hurghada is Egypt’s only open-air sand sculpture museum, showcasing incredible artworks made entirely of sand. It combines creativity, culture, and fun, offering a unique experience for visitors of all ages.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 40,
                column: "Description",
                value: "The Hurghada Grand Aquarium takes visitors on a journey through marine life, from coral reefs to jungle habitats. It promotes awareness of Egypt’s underwater ecosystems while offering an exciting and educational experience.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 41,
                column: "Description",
                value: "Makadi Water World is one of Egypt’s largest water parks, featuring thrilling slides and pools for all ages. Surrounded by resorts, it offers a refreshing adventure and family-friendly entertainment by the Red Sea.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 42,
                column: "Description",
                value: "Wadi El Rayan Waterfalls in Fayoum are Egypt’s only waterfalls, formed by natural lakes connected through the desert. The area’s serene beauty and unique landscape make it a popular eco-tourism destination.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 43,
                column: "Description",
                value: "Wadi El Hitan, or the Valley of the Whales, is a UNESCO World Heritage Site showcasing fossils of ancient whales that lived millions of years ago. It’s a fascinating window into Earth’s evolutionary history and Egypt’s prehistoric past.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 44,
                column: "Description",
                value: "Qarun Lake in Fayoum is one of the oldest natural lakes in the world, surrounded by stunning desert scenery. It attracts birdwatchers and nature lovers, offering a peaceful retreat with a touch of history and mythology.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 45,
                column: "Description",
                value: "Tunis Village in Fayoum is a charming artistic community known for its handmade pottery and traditional crafts. Overlooking Qarun Lake, it blends creativity, rural life, and natural beauty in perfect harmony.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 46,
                column: "Description",
                value: "Kom Oshim Museum displays artifacts from the ancient city of Karanis, reflecting daily life in Greco-Roman Egypt. It provides insight into Fayoum’s rich archaeological and historical heritage.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 47,
                column: "Description",
                value: "Madinet Madi Temple in Fayoum dates back to the Middle Kingdom and is dedicated to the deities Sobek and Renenutet. Hidden in the desert, it’s one of Egypt’s best-preserved temples and a hidden gem for history lovers.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 48,
                column: "Description",
                value: "Mount Sinai, also known as Jebel Musa, is a sacred mountain revered in the three major religions. The challenging climb to its summit rewards visitors with breathtaking sunrise views and a profound spiritual experience.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 49,
                column: "Description",
                value: "Saint Catherine’s Monastery, nestled in the Sinai Mountains, is a UNESCO World Heritage Site known for its ancient library and sacred Burning Bush. It stands as a symbol of faith, peace, and history.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 50,
                column: "Description",
                value: "The Colored Canyon in Sinai is a natural wonder formed by layers of sandstone in vivid shades of red, yellow, and gold. Its winding paths and stunning formations make it a favorite destination for adventure seekers and nature enthusiasts.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 51,
                column: "Description",
                value: "The Blue Hole in Dahab is one of the world’s most famous diving sites, known for its deep blue waters and stunning coral formations. It attracts divers seeking adventure and the chance to explore Egypt’s breathtaking marine life.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 52,
                column: "Description",
                value: "Abu Galum Reserve, located between Dahab and Nuweiba, is a protected area of mountains, desert, and coral reefs. It offers a rare mix of adventure and tranquility, showcasing Sinai’s natural beauty and Bedouin culture.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 53,
                column: "Description",
                value: "Nuweiba Castle, built during the Ottoman era, once served as a coastal fortress protecting trade routes. Overlooking the Red Sea, its ruins remind visitors of the region’s strategic and historical importance.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 54,
                column: "Description",
                value: "Abu Dabbab Bay in Marsa Alam is a paradise for snorkelers and divers, home to sea turtles and dugongs. Its shallow, clear waters make it one of Egypt’s most beloved natural beaches.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 55,
                column: "Description",
                value: "Sataya Dolphin Reef, also known as Dolphin House, is a coral reef lagoon in the Red Sea where wild dolphins swim freely. Visitors can snorkel alongside these graceful creatures in one of Egypt’s most magical natural experiences.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 56,
                column: "Description",
                value: "El Qulan Mangrove Forest in Marsa Alam is a unique coastal ecosystem where mangrove trees grow in saltwater. It’s a peaceful, scenic spot that highlights the ecological richness of Egypt’s Red Sea region.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 57,
                column: "Description",
                value: "Wadi El Gemal National Park in Marsa Alam covers both desert and sea, offering incredible biodiversity and ancient ruins. It’s a haven for eco-tourism and history lovers alike.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 58,
                column: "Description",
                value: "Port Ghalib Marina is a luxurious gateway to the Red Sea, featuring yachts, resorts, and vibrant nightlife. It’s a modern resort city that blends Egyptian hospitality with international elegance.");

            migrationBuilder.UpdateData(
                table: "LandMarks",
                keyColumn: "Id",
                keyValue: 59,
                column: "Description",
                value: "Samadai Dolphin House, near Marsa Alam, is a natural reef shaped like a horseshoe where spinner dolphins gather. It’s a protected marine sanctuary perfect for sustainable tourism and underwater exploration.");

            migrationBuilder.InsertData(
                table: "LandMarks",
                columns: new[] { "Id", "Description", "DestinationId", "Entry_Fee", "Name" },
                values: new object[,]
                {
                    { 60, "The Blue Hole in Marsa Alam, less known than Dahab’s, offers divers mesmerizing coral walls and crystal-clear waters. It’s a hidden gem for underwater adventurers.", 19, 50m, "Blue Hole" },
                    { 62, "Eel Garden in Dahab is famous for its colonies of garden eels that rise from the sandy seabed. It offers a surreal underwater scene and a peaceful diving experience.", 19, 0m, "Eel Garden" },
                    { 63, "Three Pools in Dahab is a natural series of shallow lagoons surrounded by coral reefs. Its crystal-clear waters and colorful marine life make it a perfect spot for snorkeling and relaxation.", 19, 40m, "Three Pools" },
                    { 65, "Laguna Beach in Dahab is a wide sandy bay with turquoise waters and gentle waves. It’s a favorite for windsurfing, kitesurfing, and peaceful seaside retreats.", 19, 0m, "Laguna Beach" },
                    { 68, "Ataqa Mountain near Suez offers panoramic views of the Red Sea and the Gulf of Suez. Its rugged beauty and ancient geological formations make it a fascinating destination for adventurers.", 11, 0m, "Ataqa Mountain" },
                    { 84, "The Matrouh War Museum showcases the history of World War II battles that took place in the Western Desert. It preserves the memory of soldiers and reveals the strategic importance of Egypt’s northwestern region.", 24, 30m, "Matrouh War Museum" },
                    { 85, "The Rommel Museum, located in a cave overlooking the sea, is dedicated to German Field Marshal Erwin Rommel. It highlights the events of World War II in North Africa and offers visitors a unique historical perspective.", 24, 40m, "Rommel Museum" },
                    { 86, "The Siwa-Matrouh Desert Area offers a breathtaking blend of golden dunes, salt lakes, and ancient oases. It’s a land of adventure and mystery where history, nature, and Bedouin traditions meet under the endless desert sky.", 24, 50m, "Siwa-Matrouh Desert Area" },
                    { 69, "The Ismailia Museum holds a remarkable collection of artifacts discovered during the construction of the Suez Canal. It highlights the area’s Pharaonic and Greco-Roman heritage.", 12, 30m, "Ismailia Museum" },
                    { 70, "Temsah Lake in Ismailia is a tranquil freshwater lake along the Suez Canal, offering scenic views and recreational activities for locals and visitors alike.", 12, 0m, "Temsah Lake" },
                    { 71, "De Lesseps House in Port Said was once home to Ferdinand de Lesseps, the visionary behind the Suez Canal. The historic building symbolizes Egypt’s role in connecting the world through maritime trade.", 12, 20m, "De Lesseps House" },
                    { 72, "The Port Said Lighthouse is one of the oldest concrete lighthouses in the world, guiding ships entering the Suez Canal since the 19th century. It’s a landmark of maritime history and innovation.", 13, 0m, "Port Said Lighthouse" },
                    { 73, "The Port Said National Museum showcases Egypt’s diverse history, from ancient artifacts to the modern Suez Canal era. It reflects the city’s unique position as a bridge between cultures.", 13, 40m, "Port Said National Museum" },
                    { 74, "The Ferdinand de Lesseps Statue once stood proudly in Port Said, commemorating the man behind the Suez Canal project. Though removed, it remains a symbol of the canal’s global significance.", 13, 0m, "Ferdinand de Lesseps Statue" }
                });
        }
    }
}
