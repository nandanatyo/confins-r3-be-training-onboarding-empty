using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefIdentityType
{
    public class ReqAddEditRefIdentityTypeObj : BaseRequestObj
    {
        [Required(ErrorMessage ="RefIdentityType Id cannot be empty")]
        public long RefIdentityTypeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100,ErrorMessage ="IdentityType Name cannot be more than 100")]
        [Required(AllowEmptyStrings =false, ErrorMessage = "IdentityType Name cannot be empty")]
        public string IdentityTypeName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10,ErrorMessage ="IdentityType Code cannot be more than 10")]
        [Required(AllowEmptyStrings = false,ErrorMessage ="IdentityType Code cannot be empty")]
        public string IdentityTypeCode { get; set; }
    }
}
