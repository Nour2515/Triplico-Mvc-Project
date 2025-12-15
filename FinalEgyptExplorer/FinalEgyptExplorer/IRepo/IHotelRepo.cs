using FinalEgyptExplorer.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinalEgyptExplorer.IRepo
{
    public interface IHotelRepo
    {
        
       public List<Hotel> GetAll();
      
       public Hotel GetById(int? id);
       
       public void Add(Hotel hotel);
        
       public void Update(Hotel hotel);
       
       public void Delete(int id);

        List<Hotel> SearchByCity(string city);

        List<Room> GetRoomsByIds(List<int> ids);

        List<Hotel> GetByDestinationId(int id);



        public void Save();
    }
}
