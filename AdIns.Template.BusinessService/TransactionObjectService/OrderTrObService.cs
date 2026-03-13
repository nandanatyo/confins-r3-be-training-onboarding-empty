using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order.OrderD;
using AdIns.Template.DTO.Response.Order;
using AdIns.Template.DTO.Response.Order.OrderD;
using AdIns.Template.DTO.Response.Product;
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
        public OrderTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResListOrderDObj> GetListOrderDByCustId(ReqByIdObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();
            res.ListOrderDObj = await (from od in context.OrderD
                                       join oh in context.OrderH on od.OrderHId equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       join p in context.Product on od.ProductId equals p.ProductId
                                       where c.CustId == req.Id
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

        public async Task<OrderH> GetOrderHById(ReqByIdObj req)
        {
            OrderH orderH = await context.OrderH.Where(x => x.OrderHId == req.Id).FirstOrDefaultAsync();
            return orderH ?? null;
        }

        public async Task<OrderH> GetOrderHByOrderNo(ReqByCodeObj req)
        {
            OrderH orderH = await context.OrderH.Where(x => x.OrderNo == req.Code).FirstOrDefaultAsync();
            return orderH ?? null;
        }

        public async Task<List<OrderD>> GetListOrderDByOrderHId(ReqByIdObj req)
        {
            List<OrderD> orderDs = await context.OrderD.Where(x => x.OrderHId == req.Id).ToListAsync();
            return orderDs;
        }

        public async Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();
            OrderH orderH = await context.OrderH.Where(x => x.OrderNo == req.Code).AsNoTracking().FirstOrDefaultAsync();
            Cust cust = await context.Cust.Where(x => x.CustId == orderH.CustId).AsNoTracking().FirstOrDefaultAsync();
            res.OrderDt = orderH.OrderDt;
            res.TotalAmount = orderH.TotalAmount;
            res.OrderHId = orderH.OrderHId;
            res.OrderNo = orderH.OrderNo;
            res.CustId = orderH.CustId;
            res.CustomerName = cust.CustFullName;
            res.IdNo = cust.IdNo;
            res.ListOrderDObj = await (from od in context.OrderD
                                       join oh in context.OrderH on od.OrderHId equals oh.OrderHId
                                       join p in context.Product on od.ProductId equals p.ProductId
                                       where oh.OrderNo == req.Code
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDId,
                                           OrderHId = od.OrderHId,
                                           ProductId = od.ProductId,
                                           ProductCode = p.ProductCode,
                                           ProductName = p.ProductName,
                                           Price = p.Price,
                                           Qty = od.Qty,
                                           Subtotal = od.Subtotal,
                                           Notes = od.Notes,
                                       }).AsNoTracking().ToListAsync();

            return res;
        }
    }
}
