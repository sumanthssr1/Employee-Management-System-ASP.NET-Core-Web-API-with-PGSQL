using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementwithPGS.Models
{
    public class Department
    {
        [Key]
        public int Department_Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(200)]
        [Required]
        public string Description { get; set; }

    }
}
