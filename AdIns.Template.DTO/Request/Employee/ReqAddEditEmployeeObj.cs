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
        public long? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDate { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }

        public long RefZipcodeId { get; set; }

        public string ContractStatus { get; set; }

        public long? OfficeId { get; set; }

        public List<ReqEmployeeFamilyObj> Families { get; set; }
    }
}
