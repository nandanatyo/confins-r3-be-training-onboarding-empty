using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqEditProductObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Category Id cannot be empty")]
        public long ProductId { get; set; }
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Product Name must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Name cannot be empty")]
        public string ProductName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Product Code must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Code cannot be empty")]
        public string ProductCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Stock cannot be empty")]
        public int Stock { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Price cannot be empty")]
        public decimal Price { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Category Id cannot be empty")]
        public long CategoryId { get; set; }
    }
}
