using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.ref_addr
{
    public class ReqAddRefAddrObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Address Code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address Code cannot be empty")]
        public string RefAddrCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Address Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address Name cannot be empty")]
        public string RefAddrName { get; set; }

    }
}
