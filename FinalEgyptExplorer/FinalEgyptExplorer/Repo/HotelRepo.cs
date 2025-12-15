using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace FinalEgyptExplorer.Repo
{
    public class HotelRepo : IHotelRepo
    {
        private readonly AppDbContext _context;

        public HotelRepo(AppDbContext context)
        {
            _context = context;
        }

        public Hotel GetById(int? id)
        {
            return _context.Hotels
                .Include(h => h.Destination)
                .Include(h => h.Rooms)
                .FirstOrDefault(h => h.Id == id);
        }

        public List<Hotel> GetAll()
        {
            return _context.Hotels
                .Include(h => h.Destination)
                .Include(h => h.Rooms)
                .ToList();
        }

        public void Add(Hotel hotel)
        {
            _context.Hotels.Add(hotel);
        }

        public void Update(Hotel hotel)
        {
            _context.Hotels.Update(hotel);
        }

        public void Delete(int id)
        {
            var hotel = GetById(id);
            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public List<Hotel> SearchByCity(string city)
        {
            city = city?.Trim().ToLower();

            return _context.Hotels
                .Include(h => h.Destination)
                .Include(h => h.Rooms)
                .Where(h => h.Destination.Name.ToLower().Contains(city))
                .ToList();
        }

        public List<Room> GetRoomsByIds(List<int> ids)
        {
            return _context.Rooms
                .Include(r => r.Hotel)
                .Where(r => ids.Contains(r.Id))
                .ToList();
        }
        public List<Hotel> GetByDestinationId(int destinationId)
        {
            return _context.Hotels
                .Include(h => h.Destination)
                .Include(h => h.Rooms)
                .Where(h => h.DestinationId == destinationId)
                .ToList();
        }
    }
}
