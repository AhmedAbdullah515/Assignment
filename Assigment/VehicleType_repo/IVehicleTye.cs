using Assigment.Models;

namespace Assigment.VehicleType_repo
{
    public interface IVehicleTye
    {
        public List<VehicleType> returnallvehicletyes();
        public void CreateVehicle(VehicleType vehicle);
        public VehicleType GetvehiclebyID(int id);

    }
}
