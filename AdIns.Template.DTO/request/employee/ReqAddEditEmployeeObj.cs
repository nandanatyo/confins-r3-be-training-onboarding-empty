using AdIns.DataModel.Base;
using AdIns.Template.DTO.request.employeefamily;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.request.employee
{
    public class ReqAddEditEmployeeObj : BaseRequestObj
    {
        public long EmployeeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee name cannot be empty")]
        public string EmployeeName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "KTP number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "KTP number cannot be empty")]
        public string KtpNo { get; set; }

        [Required]
        public bool IsMarried { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Gender number cannot be empty")]
        public string Gender { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Join date cannot be empty")]
        public DateTime JoinDt { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Employee address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee address cannot be empty")]
        public string EmployeeAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Employee phone number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee phone number cannot be empty")]
        public string EmployeePhoneNumber { get; set; }

        [Required]
        public long RefZipcodeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zipcode cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee phone number cannot be empty")]
        public string Zipcode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee phone number cannot be empty")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kota cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kota cannot be empty")]
        public string Kota { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Contract status cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Contract status cannot be empty")]
        public string ContractStatus { get; set; }

        public string EmployeeCode { get; set; }
        public string EmployeeStatus { get; set; }
        public string AssignedStatus { get; set; }
        public List<ReqEmployeeFamily> ListEmployeeFamily { get; set; }
    }
}
