using FinalEgyptExplorer.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

public class SearchHotelVM
{
    public int? SelectedDestinationId { get; set; }  
    public List<SelectListItem> Destinations { get; set; }  
}
