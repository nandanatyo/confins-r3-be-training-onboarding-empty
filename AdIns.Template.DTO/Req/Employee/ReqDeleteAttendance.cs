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
    public class ReqDeleteAttendance
    {
        [Required]
        public DateTime RequestDateTime { get; set; }
        public string RowVersion { get; set; }
        public string EmployeeNo { get; set; }
    }
}
