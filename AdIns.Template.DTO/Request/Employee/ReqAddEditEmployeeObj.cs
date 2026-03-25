using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEditEmployeeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee Code cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = true)]
        public string EmployeeCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Employee Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Name cannot be empty")]
        public string EmployeeName { get; set; }

        [Required(ErrorMessage = "Marriage Status cannot be empty")]
        public bool IsMarried { get; set; }

        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "Join Date cannot be empty")]
        public DateTime JoinDate { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Employee Phone Number cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Phone Number cannot be empty")]
        public string PhoneNumber { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Employee Identity Number cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Identity Number cannot be empty")]
        public string KtpNo { get; set; }

        [DataType(DataType.Text)]
        [StringLength(1, ErrorMessage = "Employee Gender cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Gender cannot be empty")]
        public string Gender { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Employee Address cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Address cannot be empty")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Zipcode Id cannot be empty")]
        [Range(1, long.MaxValue, ErrorMessage = "Zipcode Id must be greater than 0")]
        public long ZipcodeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Contract Status cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Contract Status cannot be empty")]
        public string ContractStatus { get; set; }

        [AllowNull]
        public List<ReqEmployeeFamilyObj> FamilyInformationList { get; set; }
    }
}
