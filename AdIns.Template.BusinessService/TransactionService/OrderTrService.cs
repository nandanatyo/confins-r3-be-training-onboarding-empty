using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DataModel.Entities;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.Order;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderTrService: BaseService, IOrderTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOrderTrObService iOrderTrObService;

        public OrderTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IOrderTrObService iOrderTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderTrObService = iOrderTrObService;
         }
         [Decorate(typeof(TransactionHandler))]
         public async Task<OrderH> AddOrder(ReqOrderHAndOrderDObj req)
         {
            decimal totalAmount = 0;
            List<OrderD> orderDetails = new List<OrderD>();

            foreach (ReqOrderDObj item in req.ListOrderD)
            {
                decimal subtotal = await iOrderTrObService.CalculateSubtotal((int)item.productId, item.qty);
                totalAmount += subtotal;

                OrderD orderDetail = new OrderD
                {
                    ProductId = item.productId,
                    Qty = item.qty,
                    Subtotal = subtotal,
                    Notes = item.notes
                };
                orderDetails.Add(orderDetail);
            }

            string orderNumber = await iOrderTrObService.GenerateOrderNumber();

            OrderH orderH = new OrderH
            {
                CustId = req.custId,
                OrderNo = orderNumber,
                TotalAmount = totalAmount,
                OrderDt = req.orderDate
            };

            await repository.AddAsync(orderH);
            await repository.SaveChangesAsync();

            foreach (OrderD orderDetail in orderDetails)
            {
                orderDetail.OrderHId = orderH.OrderHId;
                await repository.AddAsync(orderDetail);
            }

            await repository.SaveChangesAsync();
            return orderH;

        }
    }
}
