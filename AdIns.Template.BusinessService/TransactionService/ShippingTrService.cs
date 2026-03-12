using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.Shipping;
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
    public class ShippingTrService : BaseService, IShippingTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOrderTrObService iOrderTrObService;
        public ShippingTrService(TemplateContext context, 
            IOrderTrObService iOrderTrObService,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderTrObService = iOrderTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResAddShippingObj> AddShipping(ReqAddShippingObj request)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.OrderHId
            };

            var existingOrderH = await iOrderTrObService.GetOrderById(reqById);
            if (existingOrderH == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }
            if(request.ShippingDt < existingOrderH.OrderDt)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA);
            }

            Shipping newShipping = new Shipping()
            {
                OrderHId = request.OrderHId,
                ReceiverName = request.ReceiverName,
                ShippingStat = request.ShippingStat,
                ShippingDt = request.ShippingDt,
            };

            try
            {
                await repository.AddAsync(newShipping);
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
            return new ResAddShippingObj
            {
                OrderHId = newShipping.OrderHId,
                ShippingDt = newShipping.ShippingDt,
                ReceiverName = newShipping.ReceiverName,
                ShippingStat = newShipping.ShippingStat
            };
        }
    }
}
