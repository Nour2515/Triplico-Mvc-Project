using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalEgyptExplorer.Repo
{
    public class DestinationRepo : IDestinationRepo
    {

        private readonly AppDbContext _context;

        public DestinationRepo(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void Create(Destination d)
        {
            _context.Destinations.Add(d);
        }

        public void Delete(int id)
        {
            Destination D_ForDelete = GetOne(id);
            if (D_ForDelete != null)
            {
                _context.Destinations.Remove(D_ForDelete);
            }

        }
        public List<Destination> GetAll()
        {
            return _context.Destinations.AsNoTracking().ToList();
        }

        public Destination GetOne(int Id)
        {
            return _context.Destinations.FirstOrDefault(D => D.Id == Id);
        }

        public void save()
        {
            _context.SaveChanges();
        }

        public void Update(Destination d)
        {
            var ForUpdate = GetOne(d.Id);

            if (ForUpdate != null)
            {

                ForUpdate.Name = d.Name;

            }
        }



        public Destination GetOneWithLandmarks(int id)
        {
            return _context.Destinations
                .Include(d => d.LandMarks)
                .FirstOrDefault(d => d.Id == id);
        }

        public List<Destination> Search(string? keyword)
        {
            var query = _context.Destinations.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(d => d.Name.Contains(keyword));

           

            return query.ToList();
        }

        public List<SelectListItem> GetDestinationList()
        {
            return _context.Destinations
                           .Select(d => new SelectListItem
                           {
                               Value = d.Id.ToString(),
                               Text = d.Name
                           })
                           .ToList();
        }


    }
}