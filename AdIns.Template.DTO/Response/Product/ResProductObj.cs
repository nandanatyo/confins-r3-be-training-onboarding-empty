using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Product
{
    public class ResProductObj : BaseResponseObj
    {
        public long ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int stock {  get; set; }
        public decimal price { get; set; }
        public long CategoryId { get; set; }

        public string CategoryName { get; set; }
        public bool IsParent { get; set; }
        public long? ParentId { get; set; }
    }
}
