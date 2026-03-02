using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Category;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqAddShippingObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Order id cannot be empty")]
        public long OrderHId { get; set; }

        [Required]
        public DateTime ShippingDT { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Receiver name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Receiver name cannot be empty")]
        public string ReceiverName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(5, ErrorMessage = "Shipping status cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Shipping status cannot be empty")]
        public string ShippingStat { get; set; }
    }
}
