using FinalEgyptExplorer.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinalEgyptExplorer.IRepo
{
    public interface IDestinationRepo
    {
        public void Create(Destination d);
        public List<Destination> GetAll();

        public Destination GetOne(int Id);

        public void Update(Destination d);

        
        public void Delete(int Id);

       public Destination GetOneWithLandmarks(int id);

        List<Destination> Search(string? keyword);

        public List<SelectListItem> GetDestinationList();


        public void save();
    }
}
