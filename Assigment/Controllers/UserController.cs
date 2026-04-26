using Assigment.Models;
using Assigment.User_repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assigment.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser _repo;
        public UserController(IUser u)
        {
            _repo= u;
        }
        // GET: UserController
        public ActionResult Index(string name)
        {
            List<User> users;
            if (string.IsNullOrEmpty(name)) 
            {
                users = _repo.returnallusers();
            }
            else
            {
                users=_repo.SearchUser(name);
            }
                return View(users);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var user=_repo.GetUserByid(id);
            if (user == null) { return NotFound(); }
            return View(user);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
           
           _repo.Createuser(user);
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var user=_repo.GetUserByid(id);
            if (user == null) { return NotFound(); }
            return View(user);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit( User user)
        {
           _repo.UpdateUser(user);
            return RedirectToAction("Index");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var user= _repo.GetUserByid(id);
            if (user == null) { return NotFound(); }
            return View(user);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public ActionResult Deletee(int id)
        {
            var user = _repo.GetUserByid(id);
            if (user == null) { return NotFound(); }
            _repo.DeleteUser(id);
            return RedirectToAction("Index");
        }
    }
}
