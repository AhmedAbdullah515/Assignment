using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string UserName{ get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [MinLength(8),MaxLength(200)]
        public string Password { get; set; }
        [MaxLength(11),MinLength(11)]
        public string Phone { get; set; }
        public string Role { get; set; }
        public List<Driver> Drivers { get; set; }=new List<Driver>();
        public List<VehicleType>VehicleTypes { get; set; } =new List<VehicleType>();
        public List<Ride> Rides { get; set; }= new List<Ride>();
    }
}
