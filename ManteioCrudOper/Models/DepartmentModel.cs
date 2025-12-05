using System.ComponentModel.DataAnnotations;

namespace ManteioCrudOper.Models
{
    public class DepartmentModel
    {
        [Key]
        public int DeptId { get; set; }

        [Required(ErrorMessage ="Department Name is Required Field.")]
        public string DeptName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department Address is Required Field.")]
        public string DeptAddress { get; set; } = string.Empty;

        public DateTime Created_At { get; set; } = DateTime.UtcNow;

    }
}
