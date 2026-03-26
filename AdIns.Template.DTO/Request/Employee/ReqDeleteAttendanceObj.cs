using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqDeleteAttendanceObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required]
        public string EmployeeNo { get; set; }
    }
}
