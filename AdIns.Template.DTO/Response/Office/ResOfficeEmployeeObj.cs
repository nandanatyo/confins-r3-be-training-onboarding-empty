using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResOfficeEmployeeObj : BaseResponseObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode {get; set;}
        public string EmployeeName { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
    }
}