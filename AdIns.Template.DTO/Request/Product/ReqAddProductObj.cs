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
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty."),
            StringLength(100, ErrorMessage = "Name cannot be more than {1}.")]
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public long Stock { get; set; }
        public decimal Price { get; set; }
        public long CategoryId { get; set; }
    }
}
