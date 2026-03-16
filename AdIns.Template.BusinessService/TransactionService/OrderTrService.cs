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
using AdIns.Template.DTO.Request.OrderH;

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
            Cust custExist = await context.Cust
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IdNo == req.IdNo);

            if (custExist == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Customer" });

            string orderNo = await GenerateOrderNo();

            OrderH newOrder = new OrderH
            {
                CustId = custExist.CustId,
                OrderNo = orderNo,
                OrderDt = req.OrderDt
            };

            decimal total = 0;

            foreach (var item in req.OrderDetails)
            {
                OrderD detail = await orderDService
    .CreateOrderDetail(item.ProductCode, item.ProductName, item.Qty, item.Notes);

                total += detail.Subtotal;

                newOrder.OrderDs.Add(detail);
            }

            newOrder.TotalAmount = total;

            newOrder.TotalAmount = total;

            await repository.AddAsync(newOrder);
            await repository.SaveChangesAsync();

            return newOrder;
        }

        public async Task<string> GenerateOrderNo()
        {
            MasterSequence seq = await context.MasterSequences
                .FirstOrDefaultAsync(x => x.SequenceName == "ORDER");

            if (seq == null)
                throw new AdInsCustomException("Order sequence not found");

            seq.SeqNo += 1;

            context.MasterSequences.Update(seq);

            string orderNo = $"{seq.MasterCode}{seq.SeqNo.ToString().PadLeft(5, '0')}";

            return orderNo;
        }

        public async Task EditOrderAndProduct(ReqEditOrderAndProductObj req)
        {
            var orderH = await context.OrderHs
                .FirstOrDefaultAsync(x => x.OrderNo == req.OrderNo);

            if (orderH == null)
                throw new Exception("ORDER_NOT_FOUND");

            // update order header
            orderH.OrderDt = req.OrderDt;

            // update customer IdNo
            var cust = await context.Cust
                .FirstOrDefaultAsync(x => x.CustId == orderH.CustId);

            if (cust != null)
                cust.IdNo = req.IdNo;

            // delete order detail lama
            var existingDetails = context.OrderDs
                .Where(x => x.OrderHId == orderH.OrderHId);

            context.OrderDs.RemoveRange(existingDetails);

            // insert detail baru
            foreach (var item in req.ListOrderD)
            {
                var product = await context.Product
                    .FirstOrDefaultAsync(x => x.ProductCode == item.ProductCode);

                if (product == null)
                    throw new Exception("PRODUCT_NOT_FOUND");

                OrderD newDetail = new OrderD
                {
                    OrderHId = orderH.OrderHId,
                    ProductId = product.ProductId,
                    Qty = item.Qty,
                    Subtotal = item.Price * item.Qty,
                    Notes = ""
                };

                context.OrderDs.Add(newDetail);
            }

            await context.SaveChangesAsync();
        }
    }
}
