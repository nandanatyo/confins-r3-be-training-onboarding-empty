using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqAddShippingObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage ="Order Header cannot be found")]
        public long OrderHId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage ="Shipping date cannot be empty")]
        public DateTime ShippingDate { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        [StringLength(100, ErrorMessage ="Name Cannot be more than 100")]
        public string ReceiverName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Shipping state cannot be empty")]
        [StringLength(5, ErrorMessage ="Shipping state cannot be more than 5")]
        public string ShippingState { get; set; }
    }
}
