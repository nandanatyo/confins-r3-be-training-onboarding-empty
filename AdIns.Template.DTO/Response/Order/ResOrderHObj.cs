using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResOrderHObj : BaseResponseObj
    {

        public long OrderHId { get; set; }
        public long CustId { get; set; }
        public string IdNo { get; set; }
        public string OrderNo { get; set; }
        public string CustFullName { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        //public List<ResOrderDObj> ListOrderDs { get; set; }
    }
}
