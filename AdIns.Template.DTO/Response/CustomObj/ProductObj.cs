using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ProductObj
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public int Stock {  get; set; }
        public decimal Price { get; set; }
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsParent { get; set; }
        public long? ParentId { get; set; }
    }
}
