using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqGuestByIdNoObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Id Number No cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id Number No cannot be empty")]
        public string IdNo { get; set; }
    }
}
