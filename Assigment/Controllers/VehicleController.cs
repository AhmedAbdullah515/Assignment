using Assigment.Models;
using Assigment.User_repo;
using Assigment.VehicleType_repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assigment.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IVehicleTye _repo;
        private readonly IUser repo_u;
        public VehicleController(IVehicleTye V,IUser user)
        {
            _repo = V;
            repo_u = user;
        }
        // GET: VehicleController
        public ActionResult Index()
        {
            var vehicles = _repo.returnallvehicletyes();

            return View(vehicles);
        }

        // GET: VehicleController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: VehicleController/Create
        public ActionResult Create()
        {
            var VM = new VehicleVM
            {
                Users = repo_u.returnallusers()
            };
            return View(VM);
        }

        // POST: VehicleController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VehicleVM VM)
        {
            var user = repo_u.GetUserByid(VM.UserId);
            if (user != null && user.Role != "Admin")
            {
                ModelState.AddModelError("", "only admin who can create driver");
                var VMs = new VehicleVM
                {
                    Users = repo_u.returnallusers()
                };
                return View(VMs);
            }
            var vehicle = new VehicleType
            {
                UserId = VM.UserId,
                VehicleName = VM.VehicleName,
                BserFare = VM.BserFare,
            };
            _repo.CreateVehicle(vehicle);
            return RedirectToAction("Index");
        }

        // GET: VehicleController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: VehicleController/Edit/5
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

        // GET: VehicleController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: VehicleController/Delete/5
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
