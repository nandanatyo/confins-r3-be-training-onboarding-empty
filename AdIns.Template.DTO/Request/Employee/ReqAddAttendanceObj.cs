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
        [Required]
        public DateTime RequestDateTime { get; set; }

        public string RowVersion { get; set; }

        [Required]
        public string EmployeeNo { get; set; }

        [Required]
        public string EmployeeName { get; set; }
    }
}
