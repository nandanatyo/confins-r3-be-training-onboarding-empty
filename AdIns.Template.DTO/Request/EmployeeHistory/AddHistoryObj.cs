using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeHistory
{
    public class AddHistoryObj
    {
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public long OfficeId { get; set; }
        public string KtpNumber { get; set; }
        public bool IsMarried { get; set; }
        public string Gender { get; set; }
        public DateTime JoinDate { get; set; }
        public string EmployeeAddress { get; set; }
        public string PhoneNumber { get; set; }
        public long ZipcodeId { get; set; }
        public string Kelurahan { get; set; }
        public string Kecamatan { get; set; }
        public string Kota { get; set; }
        public string ContractStatus { get; set; }
        public string EmployeeStatus { get; set; }
        public string AssignedStatus { get; set; }
        public int UpdateSequence { get; set; }
    }
}
