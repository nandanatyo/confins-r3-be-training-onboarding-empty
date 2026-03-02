using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Product;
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

        public WishlistTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResWishlistListObj> GetListWishlistByCustId(ReqByIdObj req)
        {
            ResWishlistListObj res = new()
            {
                ResWishlistList = (from p in context.Product join w in context.Wishlist
                                   on p.ProductId equals w.ProductId
                                   join cat in context.Category on p.CategoryId equals cat.CategoryId
                                   join c in context.Cust on w.CustId equals c.CustId
                                   join ca in context.CustAddr on c.CustId equals ca.CustId into addrs
                                   where w.CustId == req.Id
                                   select new ResWishlistObj
                                   {
                                       WishListId = w.WishlistId,
                                       Product = new ResProductWishlistObj
                                       {
                                           ProductId = p.ProductId,
                                           ProductCode = p.ProductCode,
                                           ProductName = p.ProductName,
                                           Price = p.Price,
                                           CategoryName = cat.CategoryName
                                       },
                                        Cust = new ResCustWishlistObj()
                                        {
                                            CustId = c.CustId,
                                            CustFullName = c.CustFullName,
                                            Gender = c.Gender,
                                            Address = addrs.Select(x => x.Address).ToList()
                                        }
                                   }).AsNoTracking().ToList()
            };
            return res;
        }

        public async Task<Wishlist> GetWishlistById(ReqByIdObj req)
        {
            Wishlist res = await context.Wishlist.Where(x => x.WishlistId == req.Id).FirstOrDefaultAsync();
            return res != null ? res : null;
        }
    }
}
