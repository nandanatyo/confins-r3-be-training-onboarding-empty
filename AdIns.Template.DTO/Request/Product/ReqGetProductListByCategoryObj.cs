using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqGetProductListByCategoryObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Category ID cannot be empty")]
        public long CategoryId { get; set; }

    }
}
