using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEmployeeObj : BaseRequestObj
    {
        public long? OfficeId { get; set; }
        public long EmployeeId { get; set; }

        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePhoneNumber { get; set; }


    }
}