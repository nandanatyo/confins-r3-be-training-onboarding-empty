using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddEditOfficeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(13, ErrorMessage = "Office Code cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = true)]
        public string OfficeCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Office Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Name cannot be empty")]
        public string OfficeName { get; set; }

        [Required(ErrorMessage = "Branch Status cannot be empty")]
        public bool MainBranch { get; set; }

        [AllowNull]
        public long? OfficeParentId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Office Address cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Address cannot be empty")]
        public string Address { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Office Phone Number cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Phone Number cannot be empty")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Office Zipcode Id cannot be empty")]
        public long ZipcodeId { get; set; } 

        [AllowNull]
        public List<AddEmployeeToOfficeObj> ListOfficeEmployeeObj { get; set; }
    }
}
