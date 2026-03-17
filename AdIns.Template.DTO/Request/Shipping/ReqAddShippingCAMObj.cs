using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{

    public class ReqAddShippingCAMObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public long OrderHId { get; set; }

        public string CustFullName { get; set; }
        public string ShippingStat { get; set; }
    }    
    
}
