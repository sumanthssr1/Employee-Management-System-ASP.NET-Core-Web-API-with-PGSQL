using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementwithPGS.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [ForeignKey("Department")]
        [Required]
        public int Department_Id { get; set; }

        [Required]
        [ForeignKey("Designation")]
        public int Designation_Id { get; set; }
        [Required]
        public Status Status { get; set; }

        
    }

}
