using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqAddProductObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Code cannot be empty")]
        public string ProductCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string ProductName { get; set; }

        public int stock { get; set; }
        [Required(ErrorMessage = "Price can not be empty")]
        public decimal price { get; set; }
        [Required(ErrorMessage ="Category can not be empty")]
        public long CategoryId { get; set; }

    }
}
