using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assigment.Models
{
    public class VehicleType
    {
        [Key]
        public int VehicleTypeId { get; set; }
        [Required]
        public  string VehicleName { get; set; }
        [Range(1,int.MaxValue)]
        public int BserFare { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public List<Ride> Rides { get; set; }= new List<Ride>();
    }
}
