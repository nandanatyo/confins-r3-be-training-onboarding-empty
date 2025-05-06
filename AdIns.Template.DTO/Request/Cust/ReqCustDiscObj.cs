using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqCustDiscObj : BaseRequestObj
    {
        [Required(ErrorMessage = "CustId cannot be empty")]
        public long CustId { get; set; }
        [AllowNull]
        public int DiscountValue { get; set; }
    }
}
