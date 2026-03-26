using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.request.attendance
{
    public class ReqDeleteAttendanceObj
    {
        [Required]
        public DateTime RequestDateTime { get; set; }

        public string RowVersion { get; set; }

        [Required]
        public string EmployeeNo { get; set; }
    }
}