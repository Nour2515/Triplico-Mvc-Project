using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using FinalEgyptExplorer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalEgyptExplorer.Controllers
{
    public class HotelController : Controller
    {
        private readonly IHotelRepo _hotelRepo;
        private readonly IDestinationRepo _destinationRepo;
        public HotelController(IHotelRepo hotelRepo, IDestinationRepo destinationRepo)
        {
            _hotelRepo = hotelRepo;
            _destinationRepo = destinationRepo;
        }

        [HttpGet]
            public IActionResult Search()
        {
            var vm = new SearchHotelVM
            {
                Destinations = _destinationRepo.GetDestinationList()
            };
            return View(vm);
        }



        [HttpPost]
        public IActionResult Search(SearchHotelVM vm)
        {
            if (vm.SelectedDestinationId == null)
            {
                vm.Destinations = _destinationRepo.GetDestinationList();
                ModelState.AddModelError("", "Please select a destination.");
                return View(vm);
            }
            var hotels = _hotelRepo.GetByDestinationId(vm.SelectedDestinationId.Value);
            return View("GetAllHotels", hotels);
        }

        [HttpGet]
        public IActionResult GetAllHotels()
        {
            var hotels = _hotelRepo.GetAll();
            return View(hotels);
        }
        public IActionResult HotelDetails(int id)
        {
            var hotel = _hotelRepo.GetById(id);
            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

      


    }
}
