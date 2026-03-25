using AdIns.DataModel.Base;
using AdIns.Template.DTO.Req.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.Employee
{
    public class ReqEditEmployeeAndListEmployeeFamilyObj : BaseRequestObj
    { 
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string KtpNo { get; set; }
        public bool IsMarried { get; set; }
        public string Gender { get; set; }
        public DateTime JoinDate { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }
        public string ContractStatus { get; set; }
        public List<ReqEmployeeFamilyObj> ListEmployeeFamily { get; set; }
    }
}
