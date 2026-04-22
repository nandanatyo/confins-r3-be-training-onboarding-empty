using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeHistory
{
    public class ReqEmployeeHistoryObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee ID cannot be empty")]
        public long EmployeeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Name cannot be empty")]
        public string EmployeeName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Name cannot be empty")]
        public string EmployeeCode { get; set; }

        public long OfficeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "KTP No cannot be empty")]
        public string KtpNo { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Gender Cannot be empty!")]
        public string Gender { get; set; }

        public bool IsMarried { get; set; }

        [Required]
        public DateTime JoinDt { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Address Cannot be empty!")]
        public string EmployeeAddress { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Phone Number Cannot be empty!")]
        public string EmployeePhoneNumber { get; set; }

        public string EmployeeStatus { get; set; }

        public string ContractStatus { get; set; }

        public string AssignedStatus { get; set; }

        public long RefZipcodeId { get; set; }

        public int UpdateSeq { get; set; }
    }
}
