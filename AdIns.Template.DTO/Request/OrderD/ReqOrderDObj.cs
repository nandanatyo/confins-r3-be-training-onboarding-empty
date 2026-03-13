using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqOrderDObj : BaseRequestObj
    {
        public long ProductId { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal { get; set; }
        [DataType(DataType.Text)]
        [StringLength(4000, ErrorMessage = "Notes must be less than 4000 characters")]
        public string Notes { get; set; }
    }
}
