using Assigment.Models;

namespace Assigment.Ride_repo
{
    public interface IRide
    {
        public List<Ride> returnallRides();
        public void CreateRide(Ride ride);
        public Ride getRidebyid(int id);
        public void deleteride(int id);

    }
}
