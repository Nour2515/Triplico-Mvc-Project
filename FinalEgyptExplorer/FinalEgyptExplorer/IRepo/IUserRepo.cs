using FinalEgyptExplorer.Entities;

namespace FinalEgyptExplorer.IRepo
{
    public interface IUserRepo
    {
        public void Create(User u);

        public List<User> GetUsers();
        public List<User> GetAll();

        public User GetOne(int Id);

        public void Update(User d);


        public void Delete(int Id);

        public void save();
    }
}
