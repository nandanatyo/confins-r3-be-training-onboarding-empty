using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEditEmployeeAndFamilyObj : BaseRequestObj
    {
        public string EmployeeCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Name cannot be empty")]
        public string EmployeeName { get; set; }

        public long? OfficeId { get; set; }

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

        public List<ReqEmployeeFamilyObj> ListEmployeeFamily { get; set; }
    }
}
