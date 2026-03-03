using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqAddProductObj : BaseRequestObj
    {
        [Required(ErrorMessage = "ProductName is required")]
        [StringLength(100)]
        public string ProductCode { get; set; }
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stock is required")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "CategoryId is required")]
        public long CategoryId { get; set; }
    }
}