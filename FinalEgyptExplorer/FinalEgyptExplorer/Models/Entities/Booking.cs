using FinalEgyptExplorer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class Booking
    {

        public int Id { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public decimal TotalPrice { get; set; }

        public int NumberOfNight { get; set; }

        public int NumberOfPersons { get; set; }

        public BookingStatus Status { get; set; }

        public DateTime? Payment_Date { get; set; }

        //Forgien Key
        public int UserId { get; set; }
        public int? TripPackageId { get; set; }

        
        


        //navigations
        public User User { get; set; }
        public TripPackage TripPackage { get; set; }

        
      

        public Payment Payment { get; set; }

        public ICollection<BookingRoom> BookingRooms { get; set; }

    }
}
