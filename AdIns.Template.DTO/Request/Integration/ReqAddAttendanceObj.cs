using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Integration
{
    public class ReqAddAttendanceObj : BaseRequestObj
    {
        public string EmployeeNo { get; set; }
        public string EmployeeName { get; set; }
    }
}
