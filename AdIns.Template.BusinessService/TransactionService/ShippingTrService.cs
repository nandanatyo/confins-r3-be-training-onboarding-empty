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
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Request.Shipping;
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
    public class ShippingTrService : BaseService, IShippingTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IOrderTrObService iOrderTrObService;
        public ShippingTrService(TemplateContext context, IHttpContextAccessor ContextAncessor, 
            Func<BaseDbContext, IRepository> repository, IOrderTrObService iOrderTrObService) 
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderTrObService = iOrderTrObService;
        }
        
        [Decorate(typeof(TransactionHandler))]
        public async Task<Shipping> AddShipping(ReqAddShippingObj request)
        {
            ReqByIdObj reqId = new()
            {
                Id = request.OrderHId
            };
            OrderH order = await iOrderTrObService.GetOrderHById(reqId);
            if(order == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                 {
                    "Order H id " + request.OrderHId
                });
            }
            if(order.OrderDt > request.ShippingDT)
            {
                throw new AdInsCustomException(ExceptionConstant.DATE_OUTLIVE);
            }
            Shipping shipping = new Shipping()
            {
                OrderHId = order.OrderHId,
                ReciverName = request.ReceiverName,
                Shipping_Dt = request.ShippingDT,
                ShippingStat = request.ShippingStat
            };
            try
            {
                await repository.AddAsync(shipping);
                await repository.SaveChangesAsync();
                return shipping;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
