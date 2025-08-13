using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementwithPGS.Models
{
    public class Designation
    {
        [Key]
        public int Designation_Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
    }
}
