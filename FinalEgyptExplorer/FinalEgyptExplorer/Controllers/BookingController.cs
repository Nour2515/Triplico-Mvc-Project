using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using FinalEgyptExplorer.Repo;
using FinalEgyptExplorer.ViewModels;
using FinalEgyptExplorer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinalEgyptExplorer.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingRepo _bookingRepo;
        private readonly ITripPackageRepo _tripPackageRepo;
        private readonly IPaymentRepo _paymentRepo;
        private readonly IHotelRepo _hotelRepo;
        private readonly UserManager<User> _userManager;

        public BookingController(IBookingRepo bookingRepo, ITripPackageRepo tripPackageRepo, UserManager<User> userManager,IPaymentRepo paymentRepo, IHotelRepo hotelRepo)
        {
            _bookingRepo = bookingRepo;
            _tripPackageRepo = tripPackageRepo;
            _userManager = userManager;
            _paymentRepo = paymentRepo;
            _hotelRepo = hotelRepo;
        }
        [HttpGet]
        public IActionResult Create(int tripId)
        {
            var trip = _tripPackageRepo.GetOne(tripId);

            var vm = new CreateBookingVm
            {
                TripId = trip.Id,
                TripName = trip.Title,
                TripPricePerPerson = trip.PriceperPerson,
                Number_of_Days=trip.number_of_Days
            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> SaveCreate(CreateBookingVm model) {
            if (ModelState.IsValid) {
                model.TotalPrice = model.NumberOfPersons * model.TripPricePerPerson;
                var user = await _userManager.GetUserAsync(User);
                Booking booking = new Booking
                {
                    TripPackageId = model.TripId,
                    NumberOfPersons = model.NumberOfPersons,
                    TotalPrice = model.TotalPrice,
                    Status = BookingStatus.Pending,
                    CheckInDate = DateTime.Now,
                    CheckOutDate = DateTime.Now.AddDays(model.Number_of_Days),
                    UserId = user.Id // لاحقًا المستخدم المسجل
                };
                _bookingRepo.Create(booking);
                _bookingRepo.Save();
                return RedirectToAction("Payment", new { bookingId = booking.Id});
            }
            return View("Create",model);
        }

        public async Task<IActionResult> GetAllBooking(string? status)
        {
            var user = await _userManager.GetUserAsync(User);

            var bookings = _bookingRepo.GetAllById(user.Id);

            if (!string.IsNullOrEmpty(status))
            {
                if (Enum.TryParse<BookingStatus>(status, true, out var parsedStatus))
                {
                    bookings = bookings
                        .Where(b => b.Status == parsedStatus)
                        .ToList();
                }
            }

            return View(bookings);
        }


        [HttpGet]
        public IActionResult Payment(int bookingId)
        {
            var booking = _bookingRepo.GetById(bookingId);
            if (booking == null) return NotFound();

            if (booking.TripPackageId != null)
            {
                PaymentVM vm = new PaymentVM
                {
                    BookingId = booking.Id,
                    TripName = booking.TripPackage.Title,
                    Amount = booking.TotalPrice,
                    PaymentMethod = "Credit Card"
                };
                return View("Payment", vm);
            }
            else {
                var firstRoom = booking.BookingRooms.FirstOrDefault();
                var count = booking.BookingRooms.Count();

                PaymentVM vm = new PaymentVM
                {
                    BookingId = booking.Id,
                    HotelName = firstRoom.Room.Hotel.Name,
                    Amount = booking.TotalPrice,
                    NumberofRooms = count,
                    PaymentMethod = "Credit Card"
                };
                return View("Payment", vm);
            }
        }
        [HttpPost]
        public IActionResult SavePayment(PaymentVM model)
        {
            //ModelState.Remove("TripName");
            //ModelState.Remove("HotelName");

            if (ModelState.IsValid)
            {
                var booking = _bookingRepo.GetById(model.BookingId);//here booking is null
                if (booking != null)
                {

                    var maskedCard = model.CardNumber[^4..];
                    var payment = new Payment
                    {
                        BookingId = booking.Id,
                        Amount = model.Amount,
                        Status = "Paid",
                        PaymentMethod = model.PaymentMethod,
                        PaymentDate = DateTime.Now,
                        CardHolderName = model.CardHolderName,
                        CardNumber = maskedCard,
                        ExpiryDate = model.ExpiryDate,
                        CVV = null
                    };

                    _paymentRepo.Add(payment);
                    booking.Status = BookingStatus.Paid;
                    _paymentRepo.Save();
                    
                    return View("PaymentSuccess");
                }
            }

            return View("Payment", model);
        }

        //here start with booking Rooms


        [HttpPost]
        public IActionResult BookRooms(List<int> selectedRoomIds)
        {
            if (selectedRoomIds == null || !selectedRoomIds.Any())
                return BadRequest("No rooms selected.");

            var roomIdsString = string.Join(",", selectedRoomIds);
            var count = selectedRoomIds.Count();
            
            return RedirectToAction("CreateMultipleRooms", new { roomIds = roomIdsString, count });
        }

        [HttpGet]
        public IActionResult CreateMultipleRooms(string roomIds,int count)
        {
            var ids = roomIds.Split(',').Select(int.Parse).ToList();

            var rooms = _hotelRepo.GetRoomsByIds(ids);

            var vm = new MultiRoomBookingVm
            {
                Rooms = rooms.Select(r => new RoomBookingDetail
                {
                    RoomId = r.Id,
                    RoomType = r.Room_Type,
                    PricePerNight = r.Price_per_Night,
                    Capacity = r.Capacity,
                  

                }).ToList()
            };

            return View(vm);
        }


      
        [HttpPost]
        public async Task<IActionResult> SaveMultiRooms(MultiRoomBookingVm model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return View("login");

            // 1) حساب إجمالي السعر
            decimal totalPrice = model.Rooms.Sum(r => r.PricePerNight * r.NumberOfNights);
            int totalNights = model.Rooms.Max(r => r.NumberOfNights);
            int totalPersons = model.Rooms.Sum(r => r.NumberOfPersons);

            // 2) إنشاء حجز واحد
            var booking = new Booking
            {
                CheckInDate = model.CheckInDate,
                CheckOutDate = model.CheckInDate.AddDays(totalNights),
                TotalPrice = totalPrice,
                NumberOfNight = totalNights,
                NumberOfPersons = totalPersons,
                Status = BookingStatus.Pending,
                UserId = user.Id
               
            };

            _bookingRepo.Create(booking);
            _bookingRepo.Save(); // عشان ناخد booking.Id



            
            foreach (var room in model.Rooms)
            {
                var br = new BookingRoom
                {
                    BookingId = booking.Id,
                    RoomId = room.RoomId,
                    NumberOfPersons = room.NumberOfPersons,
                    NumberOfNights = room.NumberOfNights,
                    PricePerNight = room.PricePerNight
                };

                _bookingRepo.AddRoomToBooking(br);
            }

            _bookingRepo.Save();

            return RedirectToAction("Payment", new { bookingId = booking.Id });
        }


    }
}
