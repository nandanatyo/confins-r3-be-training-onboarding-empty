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
    public class ReqAddEditEmployeeObj : BaseRequestObj
    {
        [Required]
        public long EmployeeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee name is required.")]
        public string EmployeeName { get; set; }


        [Required]
        public bool IsMarried { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Join date is required.")]
        public DateTime JoinDt { get; set; }


        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Employee phone number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone number is required.")]
        public string EmployeePhoneNumber { get; set; }


        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "KTP number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "KTP number cannot be empty")]
        public string KtpNo { get; set; }


        [DataType(DataType.Text)]
        [StringLength(1, ErrorMessage = "Gender cannot be more than {1} letters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Gender cannot be empty")]
        public string Gender { get; set; }


        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Employee address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee address cannot be empty")]
        public string EmployeeAddress { get; set; }


        [Required]
        public long RefZipcodeId { get; set; }


        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Contract status cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Contract Status is required")]
        public string ContractStatus { get; set; }


        public ReqListEmployeeFamilyObj EmployeeFamilyList { get; set; }
    }
}
