using System;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Category;
using AdIns.Foundation.DTO.Response.Foundation.ViewDocument;

namespace AdIns.Template.DTO.Response.Product
{
    public class ResProductObj : BaseResponseObj
    {
        public long ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public long Stock { get; set; }
        public decimal Price { get; set; }

        public ResCategoryObj Category { get; set; }
    }
}
