using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Wishlist
{
    public class ReqDeleteWishlistByListProductId : BaseRequestObj
    {
        public List<long> ListProductId { get; set; }
    }
}
