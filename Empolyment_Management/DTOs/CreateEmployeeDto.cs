using System.ComponentModel.DataAnnotations;

namespace Empolyment_Management.DTOs
{
    public class CreateEmployeeDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        public string? Department { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Salary must be positive")]
        public decimal Salary { get; set; }
    }
}
