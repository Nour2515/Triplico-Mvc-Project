using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class BookingRoom
    {
        public int Id { get; set; }

        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }

        public int NumberOfPersons { get; set; }
        public int NumberOfNights { get; set; }
        public decimal PricePerNight { get; set; }
    }

}
