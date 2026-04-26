using Assigment.Models;

namespace Assigment.User_repo
{
    public class repo_user:IUser
    {
        AppdbContext db;
        public repo_user(AppdbContext context)
        {
            db=context;
        }
        public List<User> returnallusers()
        {
            var users = db.Users.ToList();
            return users;
        }
        public void Createuser(User user)
        {
            db.Users.Add(user);
            db.SaveChanges();
        }
        public void UpdateUser(User user)
        {
            db.Users.Update(user);
            db.SaveChanges();

        }
        public void DeleteUser(int id)
        {
            var user=db.Users.Find(id);
            db.Users.Remove(user);
            db.SaveChanges();
        }
        public User GetUserByid(int id)
        {
            var user= db.Users.Find(id);
            return user;

        }
        public List<User> SearchUser(string name)
        {
            return db.Users.Where(a=>a.UserName.Contains(name)).ToList();
        }
    }
}
