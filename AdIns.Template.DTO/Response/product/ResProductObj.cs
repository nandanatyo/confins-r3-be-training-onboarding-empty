using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.product
{
    public class ResProductObj : BaseResponseObj
    {
        public long ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int Stock {  get; set; }
        public decimal Price { get; set; }
        public long CategoryId { get; set; }
    }
}
