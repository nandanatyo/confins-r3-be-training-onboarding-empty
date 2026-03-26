using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.request.office
{
    public class ReqAddEditOfficeObj : BaseRequestObj
    {
        public long OfficeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Office name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office name cannot be empty")]
        public string OfficeName { get; set; }

        [Required]
        public bool MainBranch { get; set; }
        public long? OfficeParentId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Office address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office address cannot be empty")]
        public string OfficeAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Office phone number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office phone number cannot be empty")]
        public string OfficePhoneNumber { get; set; }
        public long RefZipcodeId { get; set; }
        public bool IsActive { get; set; }
        public List<ReqAddOfficeEmployee> ListEmployees { get; set; }
    }
}
