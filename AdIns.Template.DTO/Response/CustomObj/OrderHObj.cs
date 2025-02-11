using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class OrderHObj
    {
        public long CustId { get; set; }
        public string OrderNo { get; set; }

        public DateTime OrderDt { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
