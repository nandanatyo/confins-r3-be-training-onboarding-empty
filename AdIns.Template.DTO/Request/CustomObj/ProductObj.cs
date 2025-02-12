using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class ProductObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Code cannot be more than {1}")]
        [AllowNull]
        public string ProductCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        [AllowNull]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Price cannot be empty")]
        [AllowNull]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        [Required(ErrorMessage = "Category cannot be empty")]
        [AllowNull]
        public long CategoryId { get; set; }

        public LookupObj LookupProductName { get; set; }
    }
}
