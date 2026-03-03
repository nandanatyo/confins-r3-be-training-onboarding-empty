using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
	public class WishlistTrService: BaseService, IWishlistTrService
	{
		private TemplateContext context;
		private IRepository repository;
        private readonly IWishlistTrObjService iWishlistTrObjService;

		public WishlistTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor, Func<BaseDbContext, IRepository> _repository, IWishlistTrObjService _iWishlistTrObjService): base(_iHttpContextAccessor)
		{
            this.context = _context;
            this.repository = _repository(_context);
            this.iWishlistTrObjService = _iWishlistTrObjService;
        }

		[Decorate(typeof(TransactionHandler))]
		public async Task AddListWishlist(ReqAddListWishlistObj request)
		{
			List<ReqAddWishlistObj> requestList = request.ListWishlist;
			foreach (ReqAddWishlistObj list in requestList)
			{
				Wishlist wishlist = new Wishlist()
				{
					CustId = list.CustomerId,
					ProductId = list.ProductId
                };

                try
                {
                    await repository.AddAsync(wishlist);
                    await repository.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    throw new Exception(e.InnerException.Message ?? e.Message);
                }
            }
		}

        [Decorate(typeof(TransactionHandler))]
		public async Task DeleteListWishlist(ReqDeleteListWishlistObj request)
		{
            List<ReqByIdObj> requestList = request.ListWishlist;
            foreach (ReqByIdObj list in requestList)
            {

                ReqByIdObj req = new ReqByIdObj()
                {
                    Id = list.Id
                };

                Wishlist wishlist = iWishlistTrObjService.GetWishlistById(req).Result;
                if (wishlist == null)
                {
                    throw new Exception("Wishlist not available!");
                }
                
                try
                {
                    repository.Remove(wishlist);
                }
                catch (Exception e)
                {
                    throw new Exception(e.InnerException.Message ?? e.Message);
                }
            }
            await repository.SaveChangesAsync();
        }
    }
}

