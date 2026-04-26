using Assigment.Driver_repo;
using Assigment.Models;
using Assigment.User_repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assigment.Controllers
{
    public class DriverController : Controller
    {
        private readonly IDriver _repo;
        private readonly IUser repo_u;
        public DriverController(IDriver d,IUser u)
        {
            _repo = d;
            repo_u = u;
        }
        // GET: DriverController
        public ActionResult Index()
        {
            var driver = _repo.returnalldrivers();
            
            return View(driver);
        }

        // GET: DriverController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DriverController/Create
        public ActionResult Create()
        {
            var VM = new DriverVM
            {
                Users = repo_u.returnallusers(),
            }; 
            return View(VM);
        }

        // POST: DriverController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DriverVM VM)
        {
            var user = repo_u.GetUserByid(VM.UserId);
            if (user != null && user.Role != "Admin")
            {
                ModelState.AddModelError("", "only admin who can create driver");
                var VMs = new DriverVM
                {
                    Users = repo_u.returnallusers(),
                };
                return View(VMs);
            }
            var driver = new Driver
            {
                
                UserId = VM.UserId,
                Phone = VM.Phone,
                Status = VM.Status,
                LicenseNumber = VM.LicenseNumber,
                DriverName = VM.DriverName,
            };
            _repo.Createdriver(driver);
            return RedirectToAction("Index");
        }

        // GET: DriverController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DriverController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DriverController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DriverController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
