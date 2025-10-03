using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public WishlistTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Wishlist> GetListWishListByCustId(ReqByIdObj req)
        {
            Wishlist wishlist = context.Wishlist.Where(x => x.CustId == req.Id).FirstOrDefaultAsync().Result;

            return wishlist;
        }
    }
}
