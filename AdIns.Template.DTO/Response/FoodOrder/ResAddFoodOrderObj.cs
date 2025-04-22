using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.FoodOrder
{
    public class ResAddFoodOrderObj
    {
        public long FoodOrderId { get; set; }
        public long RefFoodId { get; set; }
        public int Qty { get; set; }
        public string Status { get; set; }
        public bool IsPaid { get; set; }
        public decimal Subtotal { get; set; }
        public string FoodType { get; set; }
        public DateTime DtmCrt { get; set; }
        public DateTime DtmUpd { get; set; }
        public string UsrCrt { get; set; }
        public string UsrUpd { get; set; }
    }
}
