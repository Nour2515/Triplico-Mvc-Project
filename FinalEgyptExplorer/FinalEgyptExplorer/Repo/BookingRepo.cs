using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using Microsoft.EntityFrameworkCore;

namespace FinalEgyptExplorer.Repo
{
    public class BookingRepo : IBookingRepo
    {

        private readonly AppDbContext _context;

        public BookingRepo(AppDbContext context)
        {
            _context = context;
        }

        public void Create(Booking booking)
        {
            _context.Bookings.Add(booking);
          
        }
        public List<Booking> GetAll()
        {
            return _context.Bookings
                .Include(b => b.User)
                .Include(b => b.TripPackage)
                .Include(b=>b.BookingRooms)
                .ThenInclude(r=>r.Room)
                .ThenInclude(b=>b.Hotel)
                .ToList();

        }
        public Booking GetById(int id)
        {
            return _context.Bookings
                     .Include(b => b.BookingRooms)
            .ThenInclude(br => br.Room)
                .ThenInclude(r => r.Hotel)
        .Include(b => b.TripPackage)
                .FirstOrDefault(b => b.Id == id);
        }
        public void Update(Booking booking)
        {
            _context.Bookings.Update(booking);
            
        }
        public void Delete(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                ;
            }
        }

        
        public List<Booking> GetAllById(int id)
        {
            return _context.Bookings
             .Include(b => b.User)
             .Include(b => b.TripPackage)
             .Where(b => b.UserId == id)
             .ToList();


        }

        public void AddRoomToBooking(BookingRoom model)
        {
            _context.BookingRooms.Add(model);
        }

        public void Save()
        {
            _context.SaveChanges();
        }


    }
}