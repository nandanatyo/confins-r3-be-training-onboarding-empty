using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddEditOfficeObj : BaseRequestObj
    {
        public string OfficeCode { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Name cannot be empty")]
        public string OfficeName { get; set; }

        public bool MainBranch { get; set; }

        public long? OfficeParentId { get; set; }

        public bool IsActive { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Address cannot be empty")]
        public string OfficeAddress { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Phone Number cannot be empty")]
        public string OfficePhoneNumber { get; set; }

        public long RefZipcodeId { get; set; }
        public List<ReqEmployeeIdObj> EmployeeIds { get; set; }
    }
}
