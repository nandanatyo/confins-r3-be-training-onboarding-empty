using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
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
        private readonly IWishlistTrObService iWishlistTrObService;

        public WishlistTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, WishlistTrObService iWishlistTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iWishlistTrObService = iWishlistTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResAddEditWishlistObj> AddWishlist(ReqAddEditWishlistObj request)
        {
            bool custExists = context.Cust.Any(c => c.CustId == request.CustId);
            if (!custExists)
            {
                throw new AdInsCustomException("Customer not found");
            }
            bool prodExists = context.Products.Any(p => p.ProductId == request.ProductId);
            if (!prodExists)
            {
                throw new AdInsCustomException("Product not found");
            }
            bool alreadyExists = await iWishlistTrObService.IsProductInWishlist(request.CustId, request.ProductId);
            if (alreadyExists)
            {
                throw new AdInsCustomException("Product already in wishlist");
            }

            Wishlist newWishlist = new Wishlist
            {
                CustId = request.CustId,
                ProductId = request.ProductId
            };

            try
            {
                await repository.AddAsync(newWishlist);
                await repository.SaveChangesAsync();

                ResAddEditWishlistObj response = new ResAddEditWishlistObj
                {
                    WishlistId = newWishlist.WishlistId,
                    CustId = newWishlist.CustId,
                    ProductId = newWishlist.ProductId
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<bool> DeleteWishlist(long wishlistId)
        {
            Wishlist wishlist = context.Wishlists.FirstOrDefault(w => w.WishlistId == wishlistId);
            if (wishlist == null)
            {
                throw new AdInsCustomException("Wishlist item not found");
            }

            try
            {
                repository.Remove(wishlist);
                await repository.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<int> AddWishlistRange(ReqWishlistRangeObj request)
        {
            if (request.ProductIds == null || request.ProductIds.Count == 0)
            {
                throw new AdInsCustomException("Product list cannot be empty");
            }
            bool custExists = context.Cust.Any(c => c.CustId == request.CustId);
            if (!custExists)
            {
                throw new AdInsCustomException("Customer not found");
            }
            List<long> existingProductIds = context.Wishlists
                .Where(w => w.CustId == request.CustId)
                .Select(w => w.ProductId)
                .ToList();

            List<long> newProductIds = request.ProductIds
                .Where(pid => !existingProductIds.Contains(pid))
                .Distinct()
                .ToList();

            if (newProductIds.Count == 0)
            {
                throw new AdInsCustomException("All products are already in wishlist");
            }
            List<long> existingProducts = context.Products
                .Where(p => newProductIds.Contains(p.ProductId))
                .Select(p => p.ProductId)
                .ToList();

            List<long> missingProducts = newProductIds.Where(pid => !existingProducts.Contains(pid)).ToList();
            if (missingProducts.Count > 0)
            {
                throw new AdInsCustomException($"Some products not found: {string.Join(",", missingProducts)}");
            }
            List<Wishlist> wishlistItems = new List<Wishlist>();
            foreach (long productId in newProductIds)
            {
                Wishlist wishlistItem = new Wishlist
                {
                    CustId = request.CustId,
                    ProductId = productId
                };
                wishlistItems.Add(wishlistItem);
            }

            try
            {
                await repository.AddRangeAsync(wishlistItems.Cast<object>().ToList());
                await repository.SaveChangesAsync();
                return wishlistItems.Count;
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<int> DeleteWishlistRange(ReqWishlistRangeObj request)
        {
            if (request.ProductIds == null || request.ProductIds.Count == 0)
            {
                throw new AdInsCustomException("Product list cannot be empty");
            }
            List<Wishlist> wishlistsToDelete = context.Wishlists
                .Where(w => w.CustId == request.CustId && request.ProductIds.Contains(w.ProductId))
                .ToList();

            if (wishlistsToDelete.Count == 0)
            {
                throw new AdInsCustomException("No wishlist items found to delete");
            }

            try
            {
                foreach (Wishlist wishlist in wishlistsToDelete)
                {   
                    repository.Remove(wishlist);
                }
                await repository.SaveChangesAsync();
                return wishlistsToDelete.Count;
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResWishlistListObj> GetWishlistByCustId(long custId)
        {
            bool custExists = context.Cust.Any(c => c.CustId == custId);
            if (!custExists)
            {
                throw new AdInsCustomException("Customer not found");
            }

            ResWishlistListObj response = await iWishlistTrObService.GetWishlistByCustId(custId);
            return response;
        }
    }
}
