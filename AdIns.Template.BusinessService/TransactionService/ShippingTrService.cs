using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.OrderH;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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
        private readonly IOrderHTrObService iOrderHTrObService;
        public ShippingTrService(TemplateContext context,
            IHttpContextAccessor ContextAncessor,
            Func<BaseDbContext, IRepository> repository,
            IOrderHTrObService iOrderHTrObService) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderHTrObService = iOrderHTrObService;
        }

        public async Task AddShipping(ReqAddShippingObj request)
        {
            ReqByIdObj orderH = new ReqByIdObj()
            {
                id = request.OrderHId
            };

            ResOrderHObj currOrder = await iOrderHTrObService.GetOrderHById(orderH);
            if (currOrder == null) 
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] {"Order not found"});
            }

            Shipping newShipping = new Shipping()
            {
                OrderHId = request.OrderHId,
                ShippingDate = request.ShippingDate,
                ReceiverName = request.ReceiverName,
                ShippingState = request.ShippingState
            };

            if(newShipping.ShippingDate < currOrder.OrderDate)
            {
                throw new AdInsCustomException(ExceptionConstant.DATE_ERROR,
                    new[] { "Shipping Date must be more or equal than Order" });
            }

            try
            {
                await repository.AddAsync(new Shipping());
                await repository.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
