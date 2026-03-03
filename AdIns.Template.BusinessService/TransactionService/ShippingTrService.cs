using System;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
	public class ShippingTrService: BaseService, IShippingTrService
	{
        private TemplateContext context;
        private IRepository repository;
        private readonly IOrderHTrObjService iOrderHTrObjService;

        public ShippingTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor, Func<BaseDbContext, IRepository> _repository, IOrderHTrObjService _iOrderHTrObjService) : base(_iHttpContextAccessor)
        {
            this.context = _context;
            this.repository = _repository(_context);
            this.iOrderHTrObjService = _iOrderHTrObjService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddShipping(ReqAddShippingObj request)
        {
            Shipping newShipping = new Shipping()
            {
                OrderHId = request.OrderHId,
                ShippingDt = request.ShippingDt,
                ReceiverName = request.ReceiveerName,
                ShippingStat = request.ShippingStat
            };

            ReqByIdObj req = new ReqByIdObj()
            {
                Id = request.OrderHId
            };
            OrderH order = iOrderHTrObjService.GetOrderHByOrderHId(req).Result;
            if (order == null)
            {
                throw new Exception("Order not available!");
            }
            if (order.OrderDt > request.ShippingDt)
            {
                throw new Exception("Shipping date cannot be more than order date!");
            }

            try
            {
                await repository.AddAsync(newShipping);
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }

    }
}

