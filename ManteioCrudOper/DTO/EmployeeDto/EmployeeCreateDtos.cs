using System.ComponentModel.DataAnnotations;

namespace ManteioCrudOper.DTO.EmployeeDto
{
    public class EmployeeCreateDtos
    {
        [Required(ErrorMessage = "Name is Required Field.")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "PhoneNo is Required.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "phoneNo must 10 digits and starts with 6,7,8,or 9.")]
        public string PhoneNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Required field.")]
        [EmailAddress(ErrorMessage = "Invalid Email Format.")]
        public string Email { get; set; } = string.Empty;

    }
}
