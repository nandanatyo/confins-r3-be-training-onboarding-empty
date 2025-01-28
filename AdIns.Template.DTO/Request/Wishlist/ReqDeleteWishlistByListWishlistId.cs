using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Wishlist
{
    public class ReqDeleteWishlistByListWishlistId : BaseRequestObj
    {
        public List<long> ListWishlistId { get; set; }
    }
}
