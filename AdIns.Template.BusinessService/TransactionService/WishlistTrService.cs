using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Service.QueryService;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.RefAddr;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IWishlistTrObService iWishlistTrObService;
        private readonly ICustTrObService iCustTrObService;
        private readonly IProductTrObService iProductTrObService;

        public WishlistTrService(TemplateContext context, IHttpContextAccessor ContextAncessor, 
            Func<BaseDbContext, IRepository> repository, IWishlistTrObService iWishlistTrObService,
            ICustTrObService iCustTrObService, IProductTrObService iProductTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iWishlistTrObService = iWishlistTrObService;
            this.iCustTrObService = iCustTrObService;
            this.iProductTrObService = iProductTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<List<Wishlist>> AddWishlist(ReqAddWishlistObj req)
        {
            if (req == null || req.ReqProductIdCustIdObjs == null || !req.ReqProductIdCustIdObjs.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "Payload is empty"
                });
            }
            List<Wishlist> list = new List<Wishlist>();
            foreach(ReqProductIdCustIdObj custprod in req.ReqProductIdCustIdObjs)
            {
                if (custprod.CustId < 1)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[]
                    {
                        "Cust id cannot be less than 1"
                    });
                }
                ReqByIdObj reqId = new()
                {
                    Id = custprod.CustId
                };
                ResCustAndCustAddrObj existingCust = await iCustTrObService.GetCustDataByCustId(reqId);
                if (existingCust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Cust not found"
                    });
                }
                if (custprod.ProductId < 1)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[]
                    {
                        "Product id cannot be less than 1"
                    });
                }
                ReqByIdObj reqId2 = new()
                {
                    Id = custprod.ProductId
                };
                Product existingProduct = await iProductTrObService.GetProductById(reqId2);
                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Product not found"
                    });
                }
                Wishlist wish = new()
                {
                    CustId = custprod.CustId,
                    ProductId = custprod.ProductId,
                };
                list.Add(wish);
            }
            try
            {
                await repository.AddAsync(list);
                await repository.SaveChangesAsync();
                return list;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteWishlist(ReqByIdListObj req)
        {
            if(req == null || !req.Ids.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "Payload is empty"
                });
            }
            List<Wishlist> list = new List<Wishlist>();
            foreach (var id in req.Ids)
            {
                if(id < 1)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[]
                    {
                        "Wishlind id cannot be less than 1"
                    });
                }
                ReqByIdObj reqId = new()
                {
                    Id = id,
                };
                Wishlist existingWish = await iWishlistTrObService.GetWishlistById(reqId);
                if(existingWish == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Wishlist not found"
                    });
                }
                list.Add(existingWish);
            }
            try
            {
                repository.Remove(list);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
