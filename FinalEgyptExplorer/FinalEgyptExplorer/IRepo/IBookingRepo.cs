using FinalEgyptExplorer.Entities;

namespace FinalEgyptExplorer.IRepo
{
    public interface IBookingRepo
    {
            public void Create(Booking booking);
            public List<Booking> GetAll();
            public Booking GetById(int id);
            public void Update(Booking booking);
            public void Delete(int id);
        void AddRoomToBooking(BookingRoom model);

        public List<Booking> GetAllById(int id);

        

        public void Save();
        }
    }

