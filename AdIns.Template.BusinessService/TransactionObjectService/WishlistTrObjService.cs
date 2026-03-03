using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
	public class WishlistTrObjService: BaseService, IWishlistTrObjService
	{
        private readonly TemplateContext context;

        public WishlistTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<Wishlist> GetWishlistById(ReqByIdObj request)
        {
            Wishlist wishlist = context.Wishlist.Where(a => a.WishlistId == request.Id)
                .FirstOrDefaultAsync().Result;
            return wishlist;
        }
    }
}

