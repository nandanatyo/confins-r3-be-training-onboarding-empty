using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustAddr
{
    public class ReqCustAddrObj : BaseRequestObj
    {
        public long CustAddrId { get; set; }
        public long CustId { get; set; }

        public long RefAddrId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public string Address { get; set; }
    }
}
