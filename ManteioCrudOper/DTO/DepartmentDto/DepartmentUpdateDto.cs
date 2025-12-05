using System.ComponentModel.DataAnnotations;

namespace ManteioCrudOper.DTO.DepartmentDto
{
    public class DepartmentUpdateDto
    {
        [Required(ErrorMessage = "DeptName is Required.")]
        public string DeptName { get; set; } = string.Empty;
    }
}
