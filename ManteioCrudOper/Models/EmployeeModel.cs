using System.ComponentModel.DataAnnotations;


namespace ManteioCrudOper.Models


{
    public class EmployeeModel
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Name is Required Field.")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "PhoneNo is Required.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "PhoneNo is must be 10 digits and start with 6,7,8,9.")]
        public string PhoneNo { get; set; } = string.Empty;

        [Required(ErrorMessage ="Email is Required field.")]
        [EmailAddress(ErrorMessage ="Invalid Email Format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is Required Field.")]
        [StringLength(300)]
        public string Address { get; set; } = string.Empty;

        //[Required(ErrorMessage ="Desigination is Required Field")]
        public string Designation { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;




    }
}
