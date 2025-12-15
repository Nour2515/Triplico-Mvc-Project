using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using FinalEgyptExplorer.Repo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalEgyptExplorer.Controllers
{
    
    public class DestinationController : Controller
    {
        IDestinationRepo _DestinationRepo;
        ILandMarksRepo _LandMarksRepo;
        public DestinationController(IDestinationRepo destinationRepo, ILandMarksRepo landMarksRepo)
        {
            _DestinationRepo = destinationRepo;
            _LandMarksRepo = landMarksRepo;
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAllDistination() {
            List<Destination> AllDestinations=_DestinationRepo.GetAll(); 
            return View(AllDestinations);
        }
        [AllowAnonymous]
        public IActionResult DestinationDetails(int DestId) {

            Destination d =_DestinationRepo.GetOneWithLandmarks(DestId); 

            if (d == null)
                return NotFound();


            return View(d);
        }
        [AllowAnonymous]
        public IActionResult LandMarkDetails(int id) { 
           LandMark LM=_LandMarksRepo.GetOne(id);
            return View(LM);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Search(string? keyword)
        {
            var results = _DestinationRepo.Search(keyword);
            return View(results);
        }
    }
}
