using FinalEgyptExplorer.Entities;
using System.Collections.Generic;

namespace FinalEgyptExplorer.Configuration
{
    public static class RoomSeedData
    {
        public static List<Room> LoadRooms()
        {
            var rooms = new List<Room>();
            int id = 1;

            for (int hotelId = 1; hotelId <= 80; hotelId++)
            {
                rooms.Add(new Room
                {
                    Id = id++,
                    Room_Type = "Single Room",
                    Price_per_Night = GetPrice(hotelId, "single"),
                    Capacity = 1,
                    Availability = true,
                    HotelId = hotelId
                });

                rooms.Add(new Room
                {
                    Id = id++,
                    Room_Type = "Double Room",
                    Price_per_Night = GetPrice(hotelId, "double"),
                    Capacity = 2,
                    Availability = true,
                    HotelId = hotelId
                });

                rooms.Add(new Room
                {
                    Id = id++,
                    Room_Type = "Suite",
                    Price_per_Night = GetPrice(hotelId, "suite"),
                    Capacity = 4,
                    Availability = true,
                    HotelId = hotelId
                });
            }

            return rooms;
        }

        private static int GetPrice(int hotelId, string type)
        {
            bool isLuxury = hotelId <= 10 || (hotelId >= 71 && hotelId <= 80); // القاهرة وشرم الشيخ
            bool isMid = hotelId <= 40; // مدن وسطى زي الأقصر وأسوان والإسكندرية

            return type switch
            {
                "single" => isLuxury ? 2500 : isMid ? 1500 : 1000,
                "double" => isLuxury ? 4000 : isMid ? 2500 : 1800,
                "suite" => isLuxury ? 8000 : isMid ? 5000 : 3500,
                _ => 1000
            };
        }
    }
}
