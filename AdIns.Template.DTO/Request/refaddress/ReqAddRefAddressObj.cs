using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.refaddress
{
    public class ReqAddRefAddressObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "RefAddrCode cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "RefAddrCode cannot be empty")]

        public string RefAddrCode { get; set; }



        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "RefAddrName cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "RefAddrName cannot be empty")]

        public string RefAddrName { get; set; }
    }
}
