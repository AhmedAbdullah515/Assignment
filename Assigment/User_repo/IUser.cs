using Assigment.Models;

namespace Assigment.User_repo
{
    public interface IUser
    {
        public List<User> returnallusers();
        public void Createuser(User user);
        public void UpdateUser(User user);
        public void DeleteUser(int id);
        public User GetUserByid(int id);
        public List<User> SearchUser(string name);
    }
}
