using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalEgyptExplorer.Entities
{
    public class TripPackage
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }

        public int PriceperPerson { get; set; }
        public int number_of_Days { get; set; }

        //Forgien Key
        public int DestinationId { get; set; }


        // Navigation
        public Destination Destination { get; set; }
        public ICollection<Activity> Activities { get; set; } = new List<Activity>();

        //user can book more than one trip in his book
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<TripReview> TripReviews { get; set; } = new List<TripReview>();

        //optional

        
    }
}