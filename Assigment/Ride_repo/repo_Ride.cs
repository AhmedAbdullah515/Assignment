using Assigment.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Ride_repo
{
    public class repo_Ride:IRide
    {
        AppdbContext db;
        public repo_Ride(AppdbContext context)
        {
            db=context;
        }
        public List<Ride> returnallRides()
        {
            var rides=db.Rides.Include(a=>a.User).Include(a=>a.VehicleType).Include(a=>a.Driver).ToList();
            return rides;
        }
        public void CreateRide(Ride ride)
        {
            db.Rides.Add(ride);
            db.SaveChanges();
        }
        public Ride getRidebyid(int id)
        {
            var ride=db.Rides.Include(a => a.User).Include(a => a.VehicleType).Include(a => a.Driver).FirstOrDefault(a=>a.RideId==id);
            return ride;
        }
        public void deleteride(int id)
        {
            var ride = db.Rides.Find(id);
            db.Rides.Remove(ride);
            db.SaveChanges() ;
        }

    }
}
