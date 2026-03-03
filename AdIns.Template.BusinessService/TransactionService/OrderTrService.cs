using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OrderD;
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
    public class OrderTrService : BaseService, IOrderTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOrderDTrService orderDService;

        public OrderTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IOrderDTrService orderDService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.orderDService = orderDService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrder(ReqAddOrderHAndListOrderDObj req)
        {
            if (req == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            if (req.OrderDetails == null || !req.OrderDetails.Any())
                throw new AdInsCustomException("Order details empty");

            // Validate Customer
            bool custExist = await context.Cust
                .AsNoTracking()
                .AnyAsync(x => x.CustId == req.CustId);

            if (!custExist)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Customer" });

            OrderH newOrder = new OrderH
            {
                CustId = req.CustId,
                OrderNo = req.OrderNo,
                OrderDt = req.OrderDt
            };

            decimal total = 0;

            foreach (var item in req.OrderDetails)
            {
                OrderD detail = await orderDService
                    .CreateOrderDetail(item.ProductId, item.Qty, item.Notes);

                total += detail.Subtotal;

                newOrder.OrderDs.Add(detail);
            }

            if (total != req.TotalAmount)
                throw new AdInsCustomException("Total amount mismatch");

            newOrder.TotalAmount = total;

            await repository.AddAsync(newOrder);
            await repository.SaveChangesAsync();

            return newOrder;
        }
    }
}
