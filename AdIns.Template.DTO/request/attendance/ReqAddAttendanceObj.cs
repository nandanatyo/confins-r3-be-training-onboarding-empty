using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.request.attendance
{
    public class ReqAddAttendanceObj
    {
        [Required]
        public DateTime RequestDateTime { get; set; }

        [Required]
        public string RowVersion { get; set; }

        [Required]
        public string EmployeeNo { get; set; }

        [Required]
        public string EmployeeName { get; set; }
    }
}