using System.ComponentModel.DataAnnotations;

namespace EFCoreBlazor.Model
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a department name.")]
        [Display]
        public int? Deptid { get; set; } 
        
    }
    public class DepartmentName
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
