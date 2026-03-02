using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Wishlist;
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
        private readonly IWishlistTrObService iWishlistTrObService;
        private readonly IRepository repository;
        private readonly TemplateContext context;
        public WishlistTrService(IWishlistTrObService iWishlistTrObService,
            Func<BaseDbContext, IRepository> repository,
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iWishlistTrObService = iWishlistTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResWishlistObj> AddRangeWishlist(ReqWishlistRangeObj request)
        {
            if(request.ProductIds == null || !request.ProductIds.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA);
            }

            List<Wishlist> newItems = request.ProductIds.Select(pId => new Wishlist
            {
                CustId = request.CustId,
                ProductId = pId
            }).ToList();

            try
            {
                await repository.AddRangeAsync(newItems.Cast<object>().ToList());
                await repository.SaveChangesAsync();
                return new ResWishlistObj()
                {
                    CustId = request.CustId,
                    WishlistId = newItems.FirstOrDefault().WishlistId,
                };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof (TransactionHandler))]
        public async Task DeleteWishlist(ReqByIdObj request)
        {            
            var itemsToDelete = await context.Wishlist
                .Where(x => x.CustId == request.Id)
                .ToListAsync();

            if(itemsToDelete.Count == 0)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                repository.RemoveRange(itemsToDelete.Cast<object>().ToList());
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

        }
    }
}
