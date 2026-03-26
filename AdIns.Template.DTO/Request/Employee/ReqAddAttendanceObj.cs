using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddAttendanceObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required]
        public string EmployeeNo { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee Name length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Name cannot be empty!")]
        public string EmployeeName { get; set; }
    }
}
