using System;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Employee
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