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
        [Required(AllowEmptyStrings = false, ErrorMessage = "ID cannot be empty")]
        public long OrderHId { get; set; }
        public long ProductId { get; set; }
        public int Qty { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Price { get; set; }
        public decimal TotalAmount { get; set; }
        //public string notes { get; set; }
        public string ProductCode { get; set; }

    }
}
