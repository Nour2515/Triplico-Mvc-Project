using FinalEgyptExplorer.Entities;

namespace FinalEgyptExplorer.IRepo
{
    public interface ILandMarksRepo
    {
        public void Create(LandMark d);
        public List<LandMark> GetAll();

        public LandMark GetOne(int Id);

        public void Update(LandMark d);


        public void Delete(int Id);

        public void save();
    }
}
