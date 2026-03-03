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
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id Cannot be Empty")]
        public long CustId { get; set; }
        public long RefAddrId { get; set; }
        [DataType(DataType.Text)]
        public string Address { get; set; }

    }
}
