using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Wishlist
{
    public class ReqDeleteWishlistRangeObj
    {
        public long CustId { get; set; }
        public List<long> ProductIds { get; set; }
    }
}
