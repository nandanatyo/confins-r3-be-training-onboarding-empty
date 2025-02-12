using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class WishlistTrService : BaseService, IWishlistTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public WishlistTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddWishlistRange(ReqAddListWishlistObj req)
        {
            List<WishlistObj> listReq = req.ListWishlist;
            List<Wishlist> listNewWishlist = new List<Wishlist>();

            foreach (WishlistObj wishlistObj in listReq)
            {
                Wishlist newWishlist = new Wishlist()
                {
                    CustId = wishlistObj.CustId,
                    ProductId = wishlistObj.ProductId,
                };
                listNewWishlist.Add(newWishlist);
            }
            await repository.AddRangeAsync(listNewWishlist.ToList<object>());
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteWishlistRangeByListWishlistId(ReqDeleteWishlistByListWishlistIdObj req)
        {
            List<Wishlist> listWishlist = context.Wishlist.Where(x => req.ListWishlistId.Contains(x.WishlistId)).ToList();

            repository.RemoveRange(listWishlist.ToList<object>());
            await repository.SaveChangesAsync();
        }

    }
}
