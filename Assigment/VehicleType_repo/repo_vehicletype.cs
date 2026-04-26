using Assigment.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigment.VehicleType_repo
{
    public class repo_vehicletype:IVehicleTye
    {
        AppdbContext db;
        public repo_vehicletype(AppdbContext context)
        {
            db=context;
        }
        public List<VehicleType> returnallvehicletyes()
        {
            var vehicles = db.vehicleTypes.Include(a=>a.User).ToList();
            return vehicles;
        }
        public void CreateVehicle(VehicleType vehicle)
        {
            db.vehicleTypes.Add(vehicle);
            db.SaveChanges();
        }
        public VehicleType GetvehiclebyID(int id)
        {
            var vehicle=db.vehicleTypes.Include(a=>a.User).FirstOrDefault(a=>a.VehicleTypeId== id);  
            return vehicle;
        }
    }
}
