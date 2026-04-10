using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefAddr
{
    public class ReqAddEditRefAddrObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Code cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Code cannot be empty")]
        public string RefAddrCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string RefAddrName { get; set; }
    }
}
