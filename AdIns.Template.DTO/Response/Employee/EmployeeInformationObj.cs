using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Employee
{
    public class EmployeeInformationObj
    {
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string ContractStatus { get; set; }
        
    }
}
