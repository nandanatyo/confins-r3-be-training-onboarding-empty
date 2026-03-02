using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Category;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqEditProductObj : BaseRequestObj
    {
        [Required]
        public long Id { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Code cannot be more than {1}")]
        [Required(AllowEmptyStrings = true)]
        public string ProductCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = true)]
        public string ProductName { get; set; }
        
        [Required]
        public int Stock { get; set; }
     
        [Required]
        public decimal Price { get; set; }

        [Required]
        public long CategoryId { get; set; }
    }
}
