using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class Room
    {
        public int Id { get; set; }

        public string Room_Type { get; set; }

        public int Price_per_Night { get; set; }

        public int Capacity { get; set; }

        public bool Availability { get; set; }=true;
        //Forgien Key
        public int HotelId { get; set; }

        //Navigation

        public Hotel Hotel { get; set; }

        //Diffrent Times
        

         public ICollection<BookingRoom> BookingRooms { get; set; }

    }
}
