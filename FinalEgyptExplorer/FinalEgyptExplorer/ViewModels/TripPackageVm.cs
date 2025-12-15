using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinalEgyptExplorer.ViewModels
{
    public class TripPackageVm
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public int PriceperPerson { get; set; }
        public int number_of_Days { get; set; }

        public int SelectedDestinationId { get; set; }
        public List<SelectListItem>? Destinations { get; set; }
    }
}
