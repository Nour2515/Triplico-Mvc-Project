using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace FinalEgyptExplorer.Controllers
{
    public class TripPackagesController : Controller
    {

        ITripPackageRepo _TripPackageRepo;
        public TripPackagesController(ITripPackageRepo tripPackageRepo)
        {
            _TripPackageRepo = tripPackageRepo;
        }

        [HttpGet]
        public IActionResult GetAllTrips()
        {
            var trips = _TripPackageRepo.GetAll();
            return View(trips);
        }

        public IActionResult TripDetail(int tripId)
        {
            TripPackage trip=_TripPackageRepo.GetOne(tripId);

            if (trip == null)
                return NotFound(); 

            return View(trip);
        }
    }
}
