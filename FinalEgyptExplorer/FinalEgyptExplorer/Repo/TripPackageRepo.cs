using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;

namespace FinalEgyptExplorer.Repo
{
    public class TripPackageRepo : ITripPackageRepo
    {
        private readonly AppDbContext _appDbContext;

        public TripPackageRepo(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public void Create(TripPackage T)
        {
         _appDbContext.TripPackages.Add(T);   
        }

        public void Delete(int Id)
        {
            TripPackage ForDelete = GetOne(Id);
            if (ForDelete != null)
            {
                _appDbContext.TripPackages.Remove(ForDelete);
            }
        }

        public List<TripPackage> GetAll()
        {
             return _appDbContext.TripPackages.ToList();
        }

        public TripPackage GetOne(int Id)
        {
            return _appDbContext.TripPackages.FirstOrDefault(T => T.Id == Id);
        }

        public void save()
        {
            _appDbContext.SaveChanges();
        }

        public void Update(TripPackage T)
        {
            TripPackage ForUpdate= GetOne(T.Id);
            if (ForUpdate != null)
            {
                _appDbContext.TripPackages.Update(ForUpdate);
            }
        }
    }
}
