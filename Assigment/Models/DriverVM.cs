using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class DriverVM
    {
        public int DriverId { get; set; }
        [Required]

        public string DriverName { get; set; }
        [Required]
        public string LicenseNumber { get; set; }//must be uniq in controller
        [Required]
        [MinLength(11), MaxLength(11)]
        public string Phone { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public List<User> Users { get; set; }=new List<User>();
    }
}
