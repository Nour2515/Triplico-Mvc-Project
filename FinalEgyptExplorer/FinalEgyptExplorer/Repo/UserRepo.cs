using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;

namespace FinalEgyptExplorer.Repo
{
    public class UserRepo : IUserRepo
    {

        private readonly AppDbContext _appDbContext;

        public UserRepo(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void Create(User u)
        {
            _appDbContext.Users.Add(u);
        }

        public void Delete(int Id)
        {
            User ForDelete = GetOne(Id);
            if (ForDelete != null)
            {
                _appDbContext.Users.Remove(ForDelete);
            }
        }

        public List<User> GetAll()
        {
            return _appDbContext.Users.ToList();
        }

        public User GetOne(int Id)
        {
            return _appDbContext.Users.FirstOrDefault(u => u.Id == Id);
        }

        public List<User> GetUsers()
        {
                    return _appDbContext.Users
         .Where(u => !_appDbContext.UserRoles
             .Any(ur => ur.UserId == u.Id && ur.RoleId == 1))
         .ToList();
    }

        public void save()
        {
            _appDbContext.SaveChanges();
        }

        public void Update(User u)
        {
            User ForUpdate = GetOne(u.Id);
            if (ForUpdate != null)
            {
                ForUpdate.F_Name = u.F_Name;
                ForUpdate.L_Name = u.L_Name;
                ForUpdate.UserName = u.UserName;
                ForUpdate.Email = u.Email;
                _appDbContext.Users.Update(ForUpdate);
            }
        }
    }
}