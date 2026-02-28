using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqEditProductObj : BaseRequestObj
    {
        public long ProductId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage ="Product code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage ="Product code cannot be empty")]
        public string ProductCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Product name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product name cannot be empty")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Product Stock cannot be empty")]
        public int Stock { get; set; }

        [Required(ErrorMessage ="Product Price cannot be empty")]
        public decimal Price { get; set; }

        [Required(ErrorMessage ="Categry ID Cannot be empty")]
        public long CategoryId { get; set; }
    }
}
