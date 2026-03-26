using AdIns.Template.DTO.Request.Family;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEditEmployeeObj
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string KtpNo { get; set; }
        public bool IsMarried { get; set; }
        public char Gender { get; set; }
        public DateTime JoinDt { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }
        public string ContractStatus { get; set; }
        public List<ReqEmployeeFamilyObj> FamilyList { get; set; } = new List<ReqEmployeeFamilyObj>();

    }
}
