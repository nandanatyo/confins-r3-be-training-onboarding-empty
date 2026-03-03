using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Shipping;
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
        private readonly IOrderTrObService iOrderTrObService;
        public ShippingTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IOrderTrObService iOrderTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderTrObService = iOrderTrObService; 
        }

        public async Task<Shipping> AddShipping(ReqShippingObj req)
        {
            OrderH orderH = await iOrderTrObService.GetOrderHById(req.OrderHId);

            if(req.ShippingDate < orderH.OrderDt)
            {
                throw new Exception("Shipping date cannot be earlier than order date");
            }

            Shipping shipping = new Shipping
            {
                OrderHId = req.OrderHId,
                ShippingDt = req.ShippingDate,
                ReciverName = req.ReceiverName,
                ShippingStat = req.ShippingStat
            };

            await repository.AddAsync(shipping);
            await repository.SaveChangesAsync();

            return shipping;

        }
    }
}
