using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Order;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderTrObService : BaseService, IOrderTrObService
    {
        private readonly TemplateContext context;

        public OrderTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<decimal> CalculateSubtotal(long productId, int quantity)
        {
            var product = await Task.Run(() => context.Products.FirstOrDefault(p => p.ProductId == productId));
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            decimal total = product.Price * quantity;
            return total;
        }

        public Task<string> GenerateOrderNumber()
        {
            return Task.FromResult($"{DateTime.Now:yyyyMMddHH}");
        }

        public Task<OrderH> GetOrderHById(long id)
        {
            OrderH orderH = context.OrderHs.FirstOrDefault(o => o.OrderHId == id);
            return Task.FromResult(orderH);
        }
        public async Task<List<OrderD>> GetListOrderDByOrderHId(long orderHId)
        {
            return await context.OrderDs.Where(d => d.OrderHId == orderHId).ToListAsync();
        }
        public async Task<OrderH> GetOrderHByOrderNo(string orderNo)
        {
            // Cari data header berdasarkan OrderNo (ubah ke string kalau OrderNo di DB bentuknya string)
            return await context.OrderHs.FirstOrDefaultAsync(o => o.OrderNo == orderNo.ToString());
        }
        public async Task<ResOrderDListObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResOrderDListObj res = new ResOrderDListObj();
            var orderData = await (from oh in context.OrderHs
                                   join c in context.Cust on oh.CustId equals c.CustId
                                   where oh.OrderNo == req.Code
                                   select new
                                   {
                                       oh.OrderDt,
                                       oh.TotalAmount,
                                       oh.OrderHId,
                                       oh.CustId,
                                       oh.OrderNo,
                                       c.CustFullName
                                   }).FirstOrDefaultAsync();

            res.OrderDt = orderData.OrderDt;
            res.TotalAmount = orderData.TotalAmount;
            res.OrderHId = orderData.OrderHId;
            res.CustId = orderData.CustId;
            res.OrderNo = orderData.OrderNo;
            res.CustomerName = orderData.CustFullName;

            res.ListOrderD = await (from od in context.OrderDs
                                       join oh in context.OrderHs on od.OrderHId equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       join p in context.Products on od.ProductId equals p.ProductId
                                       where oh.OrderNo == req.Code
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDId,
                                           OrderHId = od.OrderHId,
                                           ProductId = od.ProductId,
                                           ProductName = p.ProductName,
                                           Price = p.Price,
                                           Qty = od.Qty,
                                           Subtotal = od.Subtotal,
                                           Notes = od.Notes,
                                       }).ToListAsync();

            return res;
        }


    }
}
