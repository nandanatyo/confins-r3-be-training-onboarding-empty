using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderD
{
    public class ResListOrderDObj : BaseResponseObj
    {
        public long OrderDId { get; set; }
        public long OrderHId { get; set; }
        public string OrderNo { get; set; }
        public int Qty { get; set; }
        public decimal SubTotal { get; set; }
        public string Notes { get; set; }
    }
}
