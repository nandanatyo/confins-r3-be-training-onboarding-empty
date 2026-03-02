using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqOrderDObj : BaseRequestObj
    {
        public long OrderHId { get; set; }
        public long ProductId { get; set; }
        public int Qty { get; set; }
        public decimal SubTotal { get; set; }
        public string Notes { get; set; }
    }
}
