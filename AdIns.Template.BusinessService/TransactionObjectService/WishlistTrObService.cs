using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
        private readonly IProductTrObService iProductTrObService;
        private readonly ICategoryTrObService iCategoryTrObService;
        public WishlistTrObService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor,
            IProductTrObService iProductTrObService,
            ICategoryTrObService iCategoryTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }
        public async Task<List<ResWishlistObj>> GetWishlistByCustId(ReqByIdObj request)
        {
            var wishlistItems = await context.Wishlist.Where(x => x.CustId == request.Id)
                .Include(x => x.Wishlist_Products)
                .AsNoTracking()
                .ToListAsync();

            if (wishlistItems == null)
            {
                return null;
            }

            return wishlistItems.Select(w => new ResWishlistObj
            {
                WishlistId = w.WishlistId,
                ProductId = w.ProductId,
                ProductName = w.Wishlist_Products.ProductName,
                Price = w.Wishlist_Products.Price,
                CustId = w.CustId
            }).ToList();
        }

        public async Task<List<Wishlist>> GetWishlistByCustIdNoTracking(ReqByIdObj request)
        {
            var wishlistItems = await context.Wishlist.Where(x => x.CustId == request.Id)
                .Include(x => x.Wishlist_Products)
                .ToListAsync();

            if (wishlistItems == null)
            {
                return null;
            }

            return wishlistItems.Select(w => new Wishlist
            {
                WishlistId = w.WishlistId,
                ProductId = w.ProductId,
                CustId = w.CustId
            }).ToList();
        }

        public async Task<List<ResWishlistObj>> GetWishlistByWishlistId(ReqByIdObj request)
        {
            var wishlistItems = await context.Wishlist.Where(x => x.WishlistId == request.Id)
                .Include(x => x.Wishlist_Products)
                .AsNoTracking()
                .ToListAsync();

            if(wishlistItems == null)
            {
                return null;
            }

            return wishlistItems.Select(w => new ResWishlistObj
            {
                WishlistId = w.WishlistId,
                ProductId = w.ProductId,
                ProductName = w.Wishlist_Products.ProductName,
                Price = w.Wishlist_Products.Price,
                CustId = w.CustId
            }).ToList();
        }
    }
}
