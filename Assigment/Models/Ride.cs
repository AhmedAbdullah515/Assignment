using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assigment.Models
{
    public class Ride
    {
        [Key]
        public int RideId { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public string DropLocation {  get; set; }
        [Required]
        public DateTime RideDatetime { get; set; }
        [Range(1,int.MaxValue)]
        public int Fare { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public int DriverId { get; set; }
        [ForeignKey("DriverId")]
        public Driver Driver { get; set; } 
        public int VehicleTypeId { get; set; }
        [ForeignKey("VehicleTypeId")]
        public VehicleType VehicleType { get; set; }

    }
}
