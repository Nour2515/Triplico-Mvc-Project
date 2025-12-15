using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using FinalEgyptExplorer.Repo;
using FinalEgyptExplorer.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinalEgyptExplorer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        IUserRepo _userRepo;
        IHotelRepo _hotelRepo;
        ITripPackageRepo _tripPackageRepo;
        private readonly IDestinationRepo _destinationRepo;
        private readonly UserManager<User> _userManager;


        public AdminController(IUserRepo userRepo, ITripPackageRepo tripPackageRepo, IDestinationRepo destinationRepo, IHotelRepo hotelRepo, UserManager<User> userManager)
        {
            _userRepo = userRepo;
            _tripPackageRepo = tripPackageRepo;
            _destinationRepo = destinationRepo;
            _hotelRepo = hotelRepo;
            _userManager = userManager;
        }

        public IActionResult AdminPanel()
        {
            var users = _userRepo.GetAll(); 
            var trips = _tripPackageRepo.GetAll(); 

            var viewModel = new AdminViewModel
            {
                Users = users,
                TripPackages = trips
            };

            return View(viewModel);
            

        }
        public IActionResult GetAllUsers()
        {
            var users = _userRepo.GetUsers();
            return View(users);
        }

        public IActionResult GetAllTrips()
        {
            var trips = _tripPackageRepo.GetAll();
            return View(trips);
        }
        [HttpGet]
        public IActionResult AddTrip()
        {
            var vm = new TripPackageVm
            {
                Destinations = _destinationRepo.GetDestinationList()
            };
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTrip(TripPackageVm tripVm)
        {
            if (ModelState.IsValid)
            {
                TripPackage trip = new TripPackage
                {
                    Title = tripVm.Title,
                    Description = tripVm.Description,
                    PriceperPerson = tripVm.PriceperPerson,
                    number_of_Days = tripVm.number_of_Days,
                    DestinationId = tripVm.SelectedDestinationId
                };

                _tripPackageRepo.Create(trip);
                _tripPackageRepo.save();
                return RedirectToAction("GetAllTrips");
            }

   

            return View("AddTrip", tripVm);
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            User user = _userRepo.GetOne(id);
            if (user == null) return RedirectToAction("GetAllUsers");

            var vm = new userVM
            {
                Id = user.Id,
                F_Name = user.F_Name,
                L_Name = user.L_Name,
                UserName = user.UserName,
                Email = user.Email,
                
            };
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEditUser(userVM Vm)
        {
            var user = _userRepo.GetOne(Vm.Id);
            if (user == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                user.F_Name = Vm.F_Name;
                user.L_Name = Vm.L_Name;
                user.UserName = Vm.UserName;
                user.Email = Vm.Email;
                _userRepo.Update(user);
                _userRepo.save();
                return RedirectToAction("GetAllUsers", _userRepo.GetAll());
            }
           return View("EditUser", Vm);
        }
        public IActionResult DeleteUser(int id)
        {
            var user = _userRepo.GetOne(id);

            if (user == null)
                return NotFound();

            _userRepo.Delete(id);
            _userRepo.save();

            return RedirectToAction("GetAllUsers");
        }

        [HttpGet]
        public IActionResult DeleteTrip(int id)
        { 

            _tripPackageRepo.Delete(id);
            _tripPackageRepo.save();

            return RedirectToAction("GetAllTrips");
        }

        [HttpGet]
        public IActionResult AddHotel()
        {
            var vm = new HotelVM
            {
                Destinations = _destinationRepo.GetAll()
                    .Select(d => new SelectListItem
                    {
                        Text = d.Name,
                        Value = d.Id.ToString()
                    }).ToList(),
                rooms = new List<RoomVM>()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult AddHotel(HotelVM hotelVM)
        {
            if (ModelState.IsValid)
            {
                var hotel = new Hotel
                {
                    Name = hotelVM.Name,
                    Description = hotelVM.Description,
                    rating = hotelVM.Rating,
                    DestinationId = hotelVM.SelectedDestinationId,
                    Rooms = hotelVM.rooms.Select(r => new Room
                    {
                        Room_Type = r.Type,
                        Capacity = r.Capacity,
                        Price_per_Night = r.PricePerNight,
                        Availability = true
                    }).ToList()
                };

                _hotelRepo.Add(hotel);
                _hotelRepo.Save();

                return RedirectToAction("Index");
            }
            hotelVM.Destinations = _destinationRepo.GetAll()
                  .Select(d => new SelectListItem
                  {
                      Text = d.Name,
                      Value = d.Id.ToString()
                  }).ToList();

            return View(hotelVM);
        }
        [HttpGet]
        public IActionResult EditHotel(int id){
            var vm = new HotelVM
            {
                Destinations = _destinationRepo.GetAll()
                    .Select(d => new SelectListItem
                    {
                        Text = d.Name,
                        Value = d.Id.ToString()
                    }).ToList(),
                rooms = new List<RoomVM>(),
                HotelId=id,
            };
            
            return View(vm);  
        }
        [HttpPost]
        public IActionResult SaveEditHotel(HotelVM hotelVM)
        {
            Hotel hotel = _hotelRepo.GetById(hotelVM.HotelId);
            if (hotel == null)
            {
                return View();
            }
            if (ModelState.IsValid) {
            hotel.Name = hotelVM.Name;
            hotel.Description = hotelVM.Description;
            hotel.rating = hotelVM.Rating;
            hotel.DestinationId = hotelVM.SelectedDestinationId;
            }
            _hotelRepo.Update(hotel);
            _hotelRepo.Save();
            return RedirectToAction("GetAllHotels", "Hotel");


        }
        public IActionResult DeleteHotel(int id) { 
            _hotelRepo.Delete(id);
            _hotelRepo.Save();
            return RedirectToAction("GetAllHotels", "Hotel");
        }

        public async Task<IActionResult> LockUser(int Id)
        {

            User User = _userRepo.GetOne(Id);
            await _userManager.SetLockoutEndDateAsync(User, DateTimeOffset.MaxValue);
            return RedirectToAction("GetAllUsers");

        }
        public async Task<IActionResult> UnLockUser(int Id)
        {

            User User = _userRepo.GetOne(Id);
            await _userManager.SetLockoutEndDateAsync(User, null);
            return RedirectToAction("GetAllUsers");

        }


    }
}