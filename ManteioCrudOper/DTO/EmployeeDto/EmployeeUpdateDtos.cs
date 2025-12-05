using System.ComponentModel.DataAnnotations;

namespace ManteioCrudOper.DTO.EmployeeDto
{
    public class EmployeeUpdateDtos
    {
        [Required(ErrorMessage = "Name is Required Field.")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile No is required.")]
        [RegularExpression(@"^[6-9]\d{9}",ErrorMessage ="Mobile must be 10 digits and starts with 6,7,8,or 9.")]
        public string PhoneNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Required Field.")]
        [EmailAddress(ErrorMessage = "Invalid email Format.")]
        public string Email { get; set; } = string.Empty;

    }
}
