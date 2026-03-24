using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddAttendanceObj : BaseRequestObj
    {
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
    }
}
