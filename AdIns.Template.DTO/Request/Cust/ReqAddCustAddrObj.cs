using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddCustAddrObj : BaseRequestObj
    {
        public long CustAddrID { get; set; }

        [Required]
        public long RefAddrId { get; set; }

        [StringLength(100, ErrorMessage = "Address cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public string Address { get; set; }
    }
}
