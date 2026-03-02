using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustAddr
{
    public class ReqCustAddrObj : BaseRequestObj
    {
        public long RefAddrId { get; set; }
        public long CustId { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        [StringLength(100, ErrorMessage = "Address cannot be more than 100")]
        public string Address { get; set; }
    }
}
