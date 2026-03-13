using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqAddOrderDObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        public long OrderHId { get; set; }
        public string ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal{ get; set; }

        [DataType(DataType.Text)]
        [StringLength(4000, ErrorMessage = "Notes cannot be more than {1} characters")]
        public string Notes { get; set; }
    }
}
