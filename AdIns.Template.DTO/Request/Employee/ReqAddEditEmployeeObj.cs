using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEditEmployeeObj : BaseRequestObj
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDate { get; set; }
        public string PhoneNumber { get; set; }
        public string KtpNo { get; set; }
        public char Gender { get; set; }
        public string Address { get; set; }
        public long ZipcodeId { get; set; } 
        public string ContractStatus { get; set; }
        public List<ReqEmployeeFamilyObj> FamilyInformationList { get; set; }
    }
}
