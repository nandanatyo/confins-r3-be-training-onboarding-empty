using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class WishlistTrObService : BaseService, IWishlistTrObService
    {
        private readonly TemplateContext context;

        public WishlistTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResWishlistListObj> GetWishlistByCustId(long custId)
        {
            ResWishlistListObj response = new ResWishlistListObj();

            List<ResWishlistDetailObj> wishlistDetails = (from w in context.Wishlists
                                                          join p in context.Products on w.ProductId equals p.ProductId
                                                          where w.CustId == custId
                                                          select new ResWishlistDetailObj
                                                          {
                                                              WishlistId = w.WishlistId,
                                                              CustId = w.CustId,
                                                              ProductId = w.ProductId,
                                                              ProductCode = p.ProductCode,
                                                              ProductName = p.ProductName,
                                                              Price = p.Price
                                                          }).ToList();

            response.ListWishlist = wishlistDetails;
            return response;
        }

        public async Task<bool> IsProductInWishlist(long custId, long productId)
        {
            bool exists = context.Wishlists.Any(w => w.CustId == custId && w.ProductId == productId);
            return exists;
        }
    }
}
