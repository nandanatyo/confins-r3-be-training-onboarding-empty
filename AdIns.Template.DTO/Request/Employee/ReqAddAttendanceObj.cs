using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    using System;
    using System.ComponentModel.DataAnnotations;


    public class ReqAddAttendanceObj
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