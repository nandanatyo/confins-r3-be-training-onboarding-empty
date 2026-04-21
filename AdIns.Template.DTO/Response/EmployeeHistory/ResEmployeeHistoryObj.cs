using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.EmployeeHistory
{
    public class ResEmployeeHistoryObj : BaseResponseObj
    {
        public long EmployeeHistoryId { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public long OfficeId { get; set; }
        public string KtpNo { get; set; }
        public string Gender { get; set; }
        public bool IsMarried { get; set; }
        public DateTime JoinDt { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNumber { get; set; }
        public string EmployeeStatus { get; set; }
        public string ContractStatus { get; set; }
        public string AssignedStatus { get; set; }
        public long RefZipcodeId { get; set; }
        public int UpdateSeq { get; set; }
    }
}
