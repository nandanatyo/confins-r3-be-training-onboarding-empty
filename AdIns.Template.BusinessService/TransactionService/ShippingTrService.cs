using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Order;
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

        public ShippingTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IOrderTrObService iOrderTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderTrObService = iOrderTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ShipOrder(ReqShipOrder request)
        {
            //  Order validation
            ReqByIdObj reqById = new ReqByIdObj() { Id = request.OrderHId };
            ResOrderHObj resOrderH =  iOrderTrObService.GetOrderHById(reqById).Result;
            if(resOrderH == null)
            {
                throw new Exception("SHIPPING ERROR orderHId not exist: " + request.OrderHId.ToString());
            }

            // Date validation
            bool allowShipping = request.ShippingDt <= resOrderH.OrderDt? true : false;
            if(!allowShipping)
            {
                throw new Exception("SHIPPING ERROR shippingDt older than orderDt: " + request.ShippingDt.ToString());
            }

            //ReqByOdrNo reqByOdrNo = new ReqByOdrNo() { OdrNo = resOrderH.OrderNo };
            //OrderH order = iOrderTrObService.getOrderHByOrderNo(reqByOdrNo).Result;
            //order.Shippings.Add(new Shipping()
            //{
            //    OrderHId = request.OrderHId,
            //    ShippingDt = request.ShippingDt,
            //    ReceiverName = request.ReceiverName,
            //    ShippingStat = request.ShippingStat
            //});

            Shipping newShipping = new Shipping()
            {
                OrderHId = request.OrderHId,
                ShippingDt = request.ShippingDt,
                ReceiverName = request.ReceiverName,
                ShippingStat = request.ShippingStat
            };

            try
            {
                await repository.AddAsync(newShipping);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
