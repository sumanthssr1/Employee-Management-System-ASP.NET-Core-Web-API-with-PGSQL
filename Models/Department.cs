using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementwithPGS.Models
{
    public class Department
    {
        [Key]
        public int Department_Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }

    }
}
