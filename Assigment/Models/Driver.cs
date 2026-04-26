using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assigment.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }

        [Required]
        public string DriverName { get; set; }
        [Required]
        public string LicenseNumber { get; set; }
        [Required]
        [MinLength(11),MaxLength(11)]
        public string Phone { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        
        public User User { get; set; }//only admin who can create a driver 
        public List<Ride> Rides { get; set; }= new List<Ride>();
    }
}
