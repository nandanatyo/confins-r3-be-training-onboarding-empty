using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Wishlist
{
    public class ResWishlistListObj : BaseResponseObj
    {
        public List<ResWishlistDetailObj> ListWishlist { get; set; }
    }
}
