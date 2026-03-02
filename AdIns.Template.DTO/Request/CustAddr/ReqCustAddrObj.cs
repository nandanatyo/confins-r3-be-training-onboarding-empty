using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustAddr
{
    public class ReqCustAddrObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public long RefAddrId { get; set; }

        [DataType(DataType.Text)]
        public string Address { get; set; }

       
    }
}
