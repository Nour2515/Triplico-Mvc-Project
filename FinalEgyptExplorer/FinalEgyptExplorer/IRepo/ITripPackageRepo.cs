using FinalEgyptExplorer.Entities;

namespace FinalEgyptExplorer.IRepo
{
    public interface ITripPackageRepo
    {
        public void Create(TripPackage T);
        public List<TripPackage> GetAll();

        public TripPackage GetOne(int Id);

        public void Update(TripPackage T);


        public void Delete(int Id);

        public void save();
    }
}
