using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResEmployeeObj: BaseResponseObj
    {

        public long EmployeeId { get; set; }
        public long? OfficeId { get; set; }
        public string EmployeeName { get; set; }

        public string EmployeeAddress { get; set; }

        public string EmployeePhoneNumber { get; set; }

        public string EmployeeCode { get; set; }

        public string EmployeeStatus { get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
    }
}
