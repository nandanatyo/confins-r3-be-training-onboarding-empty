using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqDeleteProductObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Product code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product code cannot be empty")]

        public string ProductCode { get; set; }

    }
}
