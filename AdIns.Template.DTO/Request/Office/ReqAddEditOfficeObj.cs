using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddEditOfficeObj : BaseRequestObj
    {
        //public long OfficeId { get; set; }
        

        [DataType(DataType.Text)]
        [StringLength(13, ErrorMessage = "Office code must not exceed {1}")]
        public string OfficeCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Office Name must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Name cannot be empty")]
        public string OfficeName { get; set; }

        [Required(ErrorMessage = "Please choose true / false on Main Branch")]
        public bool MainBranch { get; set; }

        [AllowNull]
        public long? OfficeParentId { get; set; }
        public bool IsActive { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Office Address must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Address cannot be empty")]
        public string OfficeAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Office Phone Number must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office phone numbe cannot be empty")]
        public string OfficePhoneNumber { get; set; }

        [Required(ErrorMessage ="Ref Zipcode ID cannot be empty")]
        public long RefZipcodeId { get; set; }

        public List<ReqEmployeeIdForOfficeObj> EmployeeIds { get; set; }
    }
}
