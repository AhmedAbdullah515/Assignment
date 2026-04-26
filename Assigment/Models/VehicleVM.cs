using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class VehicleVM
    {
        public int VehicleTypeId { get; set; }
        [Required]
        public string VehicleName { get; set; }
        [Range(1, int.MaxValue)]
        public int BserFare { get; set; }
        public int UserId { get; set; }
        public List<User> Users { get; set; }=new List<User>();
    }
}
