using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqEditOfficeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(13, ErrorMessage = "Office Name length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Name cannot be empty!")]
        public string OfficeCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Office Name length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Name cannot be empty!")]
        public string OfficeName { get; set; }

        public long? OfficeParentId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Office Address length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Address cannot be empty!")]
        public string OfficeAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Office Phone Number length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Phone Number cannot be empty!")]
        public string OfficePhoneNumber { get; set; }

        [Required]
        public long RefZipCodeId { get; set; }

        [Required]
        public List<ReqAddEditEmployeeInOfficeObj> Employees { get; set; }
    }
}
