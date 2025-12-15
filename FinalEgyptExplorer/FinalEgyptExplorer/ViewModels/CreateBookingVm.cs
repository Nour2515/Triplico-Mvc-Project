using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace FinalEgyptExplorer.ViewModels
{
    public class CreateBookingVm
    {
        [Display(Name = "Trip ID")]
        public int TripId { get; set; }

        [Display(Name = "Trip Name")]
        public string TripName { get; set; }
        public decimal TripPricePerPerson { get; set; }

        [Required(ErrorMessage = "Please enter number of persons")]
        [Range(1, 50, ErrorMessage = "Number of persons must be between 1 and 50")]
        [Display(Name = "Number of Persons")]
        public int NumberOfPersons { get; set; }

        public int Number_of_Days { get; set; }

        [Display(Name = "Total Price")]
        public decimal TotalPrice { get; set; }

        public int UserID { get; set; }
    }
}
