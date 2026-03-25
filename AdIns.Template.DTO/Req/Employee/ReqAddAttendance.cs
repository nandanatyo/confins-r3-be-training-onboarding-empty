using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.Employee
{
    public class ReqAddAttendance : BaseRequestObj
    {
        [Required]
        public string EmployeeNo { get; set; }

        [Required]
        public string EmployeeName { get; set; }
    }
}
