using Assigment.Driver_repo;
using Assigment.Models;
using Assigment.Ride_repo;
using Assigment.User_repo;
using Assigment.VehicleType_repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assigment.Controllers
{
    public class RidsController : Controller
    {
        private readonly IRide _repo;
        private readonly IUser repo_u;
        private readonly IDriver repo_d;
        private readonly IVehicleTye repo_V;
        public RidsController(IRide R,IUser U,IDriver D,IVehicleTye V)
        {
            _repo = R;
            repo_u = U;
            repo_d = D;
            repo_V = V;
        }
        // GET: RidsController
        public ActionResult Index()
        {
            var rides = _repo.returnallRides();
            
            return View(rides);
        }

        // GET: RidsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RidsController/Create
        public ActionResult Create()
        {
            var VM = new RideVM
            {
                Users = repo_u.returnallusers(),
                Drivers = repo_d.returnalldrivers(),
                VehicleTypes = repo_V.returnallvehicletyes(),
            };
            return View(VM);
        }

        // POST: RidsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RideVM VM)
        {
            var dirver = repo_d.getdriverbyid(VM.DriverId);
            if (dirver != null && dirver.Status == "Busy")
            {
                ModelState.AddModelError("", "choos available driver");
                var VMs = new RideVM
                {
                    Users = repo_u.returnallusers(),
                    Drivers = repo_d.returnalldrivers(),
                    VehicleTypes = repo_V.returnallvehicletyes(),
                };
                return View(VMs);
            }
            var user=repo_u.GetUserByid(VM.UserId);
            if (user != null&&user.Role!="Customer")
            {
                ModelState.AddModelError("", "only Customer who can request the ride");
                var VMs = new RideVM
                {
                    Users = repo_u.returnallusers(),
                    Drivers = repo_d.returnalldrivers(),
                    VehicleTypes = repo_V.returnallvehicletyes(),
                };
                return View(VMs);
            }
            
            

            var rider = new Ride
            {
                Location = VM.Location,
                DropLocation = VM.DropLocation,
                RideDatetime = VM.RideDatetime,
                Fare = VM.Fare,
                Status = VM.Status,
                UserId = VM.UserId,
                DriverId = VM.DriverId,
                VehicleTypeId = VM.VehicleTypeId,
            };

            _repo.CreateRide(rider);
            dirver.Status = "Busy";
            repo_d.Updatedriver(dirver);

            //if (VM.RideDatetime < DateTime.Now)
            //{
            //    dirver.Status = "Available";
            //    repo_d.Updatedriver(dirver);
            //}

            return RedirectToAction("Index");
        }

        // GET: RidsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: RidsController/Edit/5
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

        // GET: RidsController/Delete/5
        public ActionResult Delete(int id)
        {
            var ride = _repo.getRidebyid(id);
            if (ride == null)
            {
                return NotFound();
            }
            return View(ride);
        }

        // POST: RidsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public ActionResult Deletee(int id)
        {
            var rid=_repo.getRidebyid(id);
            if (rid == null)
            {
                return NotFound();
            }
            _repo.deleteride(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
