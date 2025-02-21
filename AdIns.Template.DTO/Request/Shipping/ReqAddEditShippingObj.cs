using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqAddEditShippingObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public long OrderHId { get; set; }
        [AllowNull]
        public DateTime ShippingDt { get; set; }
        [AllowNull]
        public string ReceiverName { get; set; }
        [DataType(DataType.Text)]
        [StringLength(5, ErrorMessage = "Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string ShippingStat { get; set; }
    }
}
