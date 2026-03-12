using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqAddShippingObj : BaseRequestObj
    {
        public long OrderHId { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime ShippingDt { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Receiver Name must not be empty")]
        public string ReceiverName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Receiver Name must not be empty")]
        public string ShippingStat { get; set; }
    }
}
