using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Interface.TransactionService;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Wishlist;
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

        public WishlistTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndWishlist(ReqAddCustAndWishlistObj req)
        {
            if (req == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            bool isDuplicate = await context.Cust
                .AnyAsync(x => x.CustFullName == req.CustFullName);

            if (isDuplicate)
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);

            bool identityExist = await context.RefIdentityType
                .AnyAsync(x => x.RefIdentityTypeId == req.RefIdentityTypeId);

            if (!identityExist)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "IdentityType" });

            var distinctProductIds = req.ProductIds?.Distinct().ToList() ?? new List<long>();

            var existingProducts = await context.Product
                .Where(x => distinctProductIds.Contains(x.ProductId))
                .Select(x => x.ProductId)
                .ToListAsync();

            if (existingProducts.Count != distinctProductIds.Count)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Product" });

            Cust newCust = new Cust
            {
                CustFullName = req.CustFullName,
                Dob = req.Dob,
                BankName = req.BankName,
                BankBranch = req.BankBranch,
                BankAccountNo = req.BankAccountNo,
                IdNo = req.IdNo,
                Gender = req.Gender,
                IsMarried = req.IsMarried,
                RefIdentityTypeId = req.RefIdentityTypeId
            };

            foreach (var productId in distinctProductIds)
            {
                newCust.Wishlists.Add(new Wishlist
                {
                    ProductId = productId
                });
            }

            await repository.AddAsync(newCust);
            await repository.SaveChangesAsync();

            return newCust;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteCustAndWishlist(long custId)
        {
            var cust = await context.Cust
                .Include(x => x.Wishlists)
                .FirstOrDefaultAsync(x => x.CustId == custId);

            if (cust == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Customer" });

            if (cust.Wishlists != null && cust.Wishlists.Any())
            {
                context.Wishlists.RemoveRange(cust.Wishlists);
            }

            context.Cust.Remove(cust);

            await repository.SaveChangesAsync();
        }
    }
}
