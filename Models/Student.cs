using System.ComponentModel.DataAnnotations;

namespace LinqinCrudOpeation.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string? FirstName { get; set; }
        [Required]
        public string? LastName { get; set; }
        [Required]
        public string? Address { get; set; }
        [Required]
        public string? MobileNo { get; set; }
        [Required]
        public int Age { get; set; }
    }
}
