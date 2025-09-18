using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Shipping;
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
    public class ShippingTrService : BaseService, IShippingTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOrderHTrObService iOrderHTrObService;
        private readonly IShippingTrObService iShippingTrObService;
        private readonly ICustTrObService iCustTrObService;

        public ShippingTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IOrderHTrObService iOrderHTrObService, IShippingTrObService iShippingTrObService, ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iShippingTrObService = iShippingTrObService;
            this.iOrderHTrObService = iOrderHTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditShipping(ReqAddEditShippingObj request)
        {

            ReqByShippingDtObj reqByShippingDt = new ReqByShippingDtObj()
            {
                ShippingDt = request.ShippingDt
            };

            Shipping currShipping = iShippingTrObService.GetShippingByShippingDt(reqByShippingDt).Result;

            //Validation Order H Id
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.OrderHId
            };

            OrderH isExist = iOrderHTrObService.GetOrder_HByOrder_HId(reqById).Result;

            if (isExist == null)
            {
                string[] err = { "OrderHId " + request.OrderHId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if (currShipping != null)
            {
                currShipping.OrderHId = request.OrderHId;
                currShipping.ReceiverName = request.ReceiverName;
                currShipping.ShippingStat = request.ShippingStat;
            }
            else
            {
                Shipping newShipping = new Shipping()
                {
                    OrderHId = request.OrderHId,
                    ShippingDt = DateTime.Now,
                    ReceiverName = request.ReceiverName,
                    ShippingStat = request.ShippingStat
                };
                await repository.AddAsync(newShipping);
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddShipping(ReqAddShippingObj request)
        {
            //Validation Order H Id
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.OrderHId
            };

            OrderH orderHObj = iOrderHTrObService.GetOrder_HByOrder_HId(reqById).Result;

            if (orderHObj == null)
            {
                string[] err = { "OrderHId " + request.OrderHId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            ReqByIdObj custObj = new ReqByIdObj()
            {
                Id = orderHObj.CustId
            };

            Cust custName = iCustTrObService.GetCustByCustIdForUpdate(custObj).Result;

            Shipping newShipping = new Shipping()
            {
                OrderHId = request.OrderHId,
                ShippingDt = DateTime.Now,
                ReceiverName = custName.CustFullName,
                ShippingStat = request.ShippingStat,
            };
            await repository.AddAsync(newShipping);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrderShipping(ReqAddShippingObj request)
        {
            //Validation Order H Id
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.OrderHId
            };

            OrderH orderHObj = iOrderHTrObService.GetOrder_HByOrder_HId(reqById).Result;

            if (orderHObj == null)
            {
                string[] err = { "OrderHId " + request.OrderHId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            Shipping newShipping = new Shipping()
            {
                OrderHId = request.OrderHId,
                ShippingDt = DateTime.Now,
                ReceiverName = request.CustFullName,
                ShippingStat = CommonConstant.SHIPPING_DONE,
            };
            await repository.AddAsync(newShipping);
            await repository.SaveChangesAsync();
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteShipping(ReqByShippingDtObj request)
        {
            ReqByShippingDtObj reqByShippingDt = new ReqByShippingDtObj()
            {
                ShippingDt = request.ShippingDt
            };

            Shipping isExist = iShippingTrObService.GetShippingByShippingDt(reqByShippingDt).Result;

            if (isExist == null)
            {
                string[] err = { "Shipping " + request.ShippingDt };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            repository.Remove(isExist);
            await repository.SaveChangesAsync();
        }

        public async Task UpdateShippingStats(string stats)
        {
            Console.WriteLine("Masuk ke Shipping");
            List<Shipping> shippingEntities = await context.Shipping.OrderByDescending(s => s.ShippingDt).Take(10).ToListAsync();

            foreach (Shipping shipping in shippingEntities)
            {
                shipping.ShippingStat = stats;
            }

            foreach (var entry in context.ChangeTracker.Entries<Shipping>())
            {
                Console.WriteLine($"Entity: {entry.Entity.GetType().Name}, State: {entry.State}");
                foreach (var prop in entry.Properties)
                {
                    Console.WriteLine($"  {prop.Metadata.Name} = {prop.CurrentValue ?? "NULL"}");
                }
            }

            await repository.SaveChangesAsync();
        }

        public async Task AddShippingForBatch(ReqAddShippingObj request)
        {
            Shipping newShipping = new Shipping()
            {
                OrderHId = request.OrderHId,
                ShippingDt = DateTime.Now,
                ReceiverName = request.CustFullName,
                ShippingStat = request.ShippingStat,
            };
            await repository.AddAsync(newShipping);
            await repository.SaveChangesAsync();
        }

    }
}
