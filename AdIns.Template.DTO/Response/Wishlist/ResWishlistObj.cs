using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Wishlist
{
    public class ResWishlistObj
    {
        public long WishListId { get; set; }
        public ResProductWishlistObj Product { get; set; }
        public ResCustWishlistObj Cust { get; set; }
    }
}
