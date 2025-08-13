using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementwithPGS.Models
{
    public class Users
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [PasswordPropertyText]
        public string Password { get; set; }
        [Required]
        public Roles Role { get; set; }
        [Required]
        public Status Status {  get; set; }
    }
    public enum Roles
    {
        Admin,
        HR,
        Employee
    }
    public enum Status
    {
        Active,
        Inactive
    }
}

