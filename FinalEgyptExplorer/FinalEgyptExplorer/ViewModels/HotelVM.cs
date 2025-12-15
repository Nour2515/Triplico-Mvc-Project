using FinalEgyptExplorer.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinalEgyptExplorer.ViewModels
{
    public class HotelVM
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Rating { get; set; }

        public int SelectedDestinationId { get; set; }
        public List<SelectListItem>? Destinations { get; set; }

        public List<RoomVM> rooms { get; set; } = new();

        public int? HotelId { get; set; }
    }

}
