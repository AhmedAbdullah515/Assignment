using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class RideVM
    {
        public int RideId { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public string DropLocation { get; set; }
        [Required]
        public DateTime RideDatetime { get; set; }
        [Range(1, int.MaxValue)]
        public int Fare { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public List<User> Users { get; set; }=new List<User>();
        public int VehicleTypeId { get; set; }
        public List <VehicleType> VehicleTypes { get; set; }=new List<VehicleType>();
        public int DriverId { get; set; }
        public List<Driver> Drivers { get; set; } =new List<Driver>();
    }
}
