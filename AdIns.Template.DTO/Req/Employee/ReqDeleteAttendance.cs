using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.Employee
{
    public class ReqDeleteAttendance : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee No cannot be empty")]
        public string EmployeeNo { get; set; }
    }
}
