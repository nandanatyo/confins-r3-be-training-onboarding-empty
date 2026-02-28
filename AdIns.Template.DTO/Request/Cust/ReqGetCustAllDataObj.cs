using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqGetCustAllDataObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Customer ID cannot be empty")]
        public long CustId { get; set; }

    }
}
