using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using Microsoft.EntityFrameworkCore;

namespace FinalEgyptExplorer.Repo
{
    public class LandMarksRepo : ILandMarksRepo
    {

        private readonly AppDbContext _appDbContext;

        public LandMarksRepo(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public void Create(LandMark LM)
        {
            _appDbContext.LandMarks.Add(LM);
        }

        public void Delete(int Id)
        {
            LandMark lM_ForDelete = GetOne(Id);
            if (lM_ForDelete != null)
            {
                _appDbContext.LandMarks.Remove(lM_ForDelete);
            }
        }

        public List<LandMark> GetAll()
        {
            return _appDbContext.LandMarks.ToList();
        }

        public LandMark GetOne(int Id)
        {
            return _appDbContext.LandMarks.Include(d => d.Destination).FirstOrDefault(l => l.Id == Id);
        }

        public void save()
        {
            _appDbContext.SaveChanges();
        }

        public void Update(LandMark L)
        {
            var ForUpdate = GetOne(L.Id);

            if (ForUpdate != null)
            {

                ForUpdate.Name = L.Name;
                ForUpdate.Entry_Fee = L.Entry_Fee;
                

            }
        }
    }
}
