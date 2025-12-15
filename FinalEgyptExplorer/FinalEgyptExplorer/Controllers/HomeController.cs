using FinalEgyptExplorer.Models;
using FinalEgyptExplorer.IRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using FinalEgyptExplorer.Entities;

namespace EgyptExploring.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDestinationRepo _destinationRepo;
        public HomeController(IDestinationRepo destinationRepo)
        {
            _destinationRepo = destinationRepo;
        }
        [HttpGet]


        [HttpGet]
        public IActionResult AboutUs()
        {

            return View();
        }

        public IActionResult Index(int page = 1, int pageSize = 5)
        {
            List<Destination> items = _destinationRepo.GetAll()
                                .OrderBy(p => p.Name)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

            int totalItems = _destinationRepo.GetAll().Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;

            return View("Index", items);
        }


    }
}