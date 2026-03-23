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
    public class ReqAddEmployeeAndFamilyObj : BaseRequestObj
    {
        public long EmployeeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee Name must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Name cannot be empty")]
        public string EmployeeName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee Code must not exceed {1}")]
        public string EmployeeCode { get; set; }
        public long? OfficeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "KTP must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "KTP cannot be empty")]
        public string KtpNo { get; set; }

        [Required(ErrorMessage = "Gender cannot be empty")]
        public string Gender { get; set; }
        
        [Required(ErrorMessage = "Marriage Status cannot be empty")]
        public bool IsMarried { get; set; }

        [Required(ErrorMessage = "Join Date cannot be empty")]
        public DateTime JoinDt  { get; set; }


        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Employee Address must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Address cannot be empty")]
        public string EmployeeAddress { get; set; }


        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Employee Phone Numbe must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Phone Number cannot be empty")]
        public string EmployeePhoneNumber { get; set; }


        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Employee Status must not exceed {1}")]
        public string EmployeeStatus { get; set; }


        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Contract Status must not exceed {1}")]
        public string ContractStatus { get; set; }


        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Assigned Status must not exceed {1}")]
        public string AssignedStatus { get; set; }

        [Required(ErrorMessage = "Ref Zipcode ID cannot be empty")]
        public long RefZipcodeId { get; set; }

        public List<ReqEmployeeFamilyObj> ListEmployeeFamilyObj { get; set; }
    }
}
