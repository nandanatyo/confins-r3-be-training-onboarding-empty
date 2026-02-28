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
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product code cannot be empty")]
        public long ProductId { get; set; }

    }
}
