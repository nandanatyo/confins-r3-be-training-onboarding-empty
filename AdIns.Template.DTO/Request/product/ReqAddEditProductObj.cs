using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.product
{
    public class ReqAddEditProductObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Product Code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Code cannot be empty")]
        public string ProductCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Product Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Name cannot be empty")]
        public string ProductName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Price cannot be null")]
        public int Stock { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Price cannot be empty")]
        public decimal Price { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "CategoryID cannot be empty")]
        public long CategoryId { get; set; }
    }
}
