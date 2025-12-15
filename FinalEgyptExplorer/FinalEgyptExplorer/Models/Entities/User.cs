using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace FinalEgyptExplorer.Entities
{
    public class User : IdentityUser<int> 
    {
        public string F_Name { get; set; }
        public string L_Name { get; set; }

         public ICollection<Booking> Bookings { get; set; }
        public ICollection<TripReview> TripReviews { get; set; }
       
    }
}
