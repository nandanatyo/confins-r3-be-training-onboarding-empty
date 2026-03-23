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
    public class ReqAddEmployeeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee Name length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Name cannot be empty!")]
        public string EmployeeName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Employee Name length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "KTP No cannot be empty!")]
        public string KtpNo { get; set; }

        [Required]
        public bool IsMarried { get; set; }

        [Required]
        public char Gender { get; set; }

        [DataType(DataType.Date)]
        [Required]
        public DateTime JoinDt { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Employee Address length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Address cannot be empty!")]
        public string EmployeeAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Employee Phone Number length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Phone Number cannot be empty!")]
        public string EmployeePhoneNumber { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "ZipCode length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ZipCode cannot be empty!")]
        public string ZipCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty!")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kelurahan cannot be empty!")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kota length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kota cannot be empty!")]
        public string Kota { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Contract Status length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Contract Status cannot be empty!")]
        public string ContractStatus { get; set; }

        [Required]
        public List<ReqAddEmployeeFamilyObj> Families { get; set; }
    }
}
