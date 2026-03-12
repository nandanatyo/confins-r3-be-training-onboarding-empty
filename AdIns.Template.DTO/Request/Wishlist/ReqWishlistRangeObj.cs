using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Wishlist
{
    public class ReqWishlistRangeObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Cust Id cannot be empty!")]
        public long CustId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Id cannot be empty!")]
        public List<long> ProductIds { get; set; }
    }
}
