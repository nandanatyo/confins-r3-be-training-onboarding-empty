using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqAddEditEmployeeObj: BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string EmployeeName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Code cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Code cannot be empty")]
        public string EmployeeCode { get; set; }

        [Required]
        public bool IsMarried { get; set; }

        [Required]
        public DateTime JoinDt { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Phone Number cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone Number cannot be empty")]
        public string EmployeePhoneNumber { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "KTP No cannot be longer than 20 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "KTP No cannot be empty")]
        public string KtpNo { get; set; }

        [DataType(DataType.Text)]
        [StringLength(1, ErrorMessage = "Gender cannot be longer than 1 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Gender cannot be empty")]
        public string Gender { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public string EmployeeAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zipcode cannot be longer than 10 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zipcode cannot be empty")]
        public string Zipcode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be longer than 50 characters.")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan cannot be longer than 50 characters.")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kota cannot be longer than 50 characters.")]
        public string Kota { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Employee Status cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee Status cannot be empty")]
        public string EmployeeStatus { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Contract Status cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Contract Status cannot be empty")]
        public string ContractStatus { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Assigned Status cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Assigned Status cannot be empty")]
        public string AssignedStatus { get; set; }

        [DataType(DataType.Text)]
        [StringLength(13, ErrorMessage = "Office Name cannot be longer than 13 characters.")]
        public string OfficeName { get; set; }

        public List<ReqEmployeeFamilyObj> ListEmployeeFamily {  get; set; }
    }
}
