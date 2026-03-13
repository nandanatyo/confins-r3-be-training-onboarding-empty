using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Order;
using AdIns.Template.DTO.Response.OrderD;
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
        public OrderTrObService(TemplateContext context
            ,IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListOrderDObj> GetListOrderDByCustId(ReqByIdObj request)
        {
            var orderDetails = await context.OrderD
                .Include(x => x.OrderHs)
                .Where(x => x.OrderHs.CustId == request.Id)
                .AsNoTracking()
                .ToListAsync();

            var items = orderDetails.Select(d => new OrderDObj()
            {
                OrderDId = d.OrderDId,
                OrderHId = d.OrderHId,
                ProductId = d.ProductId,
                Qty = d.Qty,
                Notes = d.Notes,
                Subtotal = d.SubTotal
            }).ToList();

            return new ResListOrderDObj
            {
                ListOrderDObj = items
            };
        }

        public async Task<List<OrderD>> GetListOrderDByOrderHId(ReqByIdObj request)
        {
            List<OrderD> orderDs = await context.OrderD.Where(x => x.OrderHId == request.Id).ToListAsync();
            return orderDs;
        }

        public async Task<ResOrderHObj> GetOrderById(ReqByIdObj request)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderHId == request.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            if (orderH == null)
            {
                return null;
            }

            ResOrderHObj res = new ResOrderHObj()
            {
                OrderHId = orderH.OrderHId,
                CustId = orderH.CustId,
                OrderNo = orderH.OrderNo,
                OrderDt = orderH.OrderDt,
                TotalAmount = orderH.TotalAmount,
            };

            return res;
        }

        public async Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();
            var orderData = await (from o in context.OrderH
                               join c in context.Cust on o.CustId equals c.CustId
                               where o.OrderNo == req.Code
                               select new
                               {
                                   o.OrderHId,
                                   o.OrderNo,
                                   o.OrderDt,
                                   o.TotalAmount,
                                   c.IdNo,
                                   o.CustId,
                                   c.CustFullName
                               }).FirstOrDefaultAsync();
            res.OrderHId = orderData.OrderHId;
            res.OrderNo = orderData.OrderNo;
            res.OrderDt = orderData.OrderDt;
            res.TotalAmount = orderData.TotalAmount;
            res.CustId = orderData.CustId;
            res.CustFullName = orderData.CustFullName;
            res.ListOrderDObj = await (from od in context.OrderD
                                       join oh in context.OrderH on od.OrderHId equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       join p in context.Product on od.ProductId equals p.ProductId
                                       where oh.OrderNo == req.Code
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDId,
                                           OrderHId = od.OrderHId,
                                           ProductId = od.ProductId,
                                           ProductName = p.ProductName,
                                           Price = p.Price,
                                           Qty = od.Qty,
                                           Subtotal = od.SubTotal,
                                           Notes = od.Notes,
                                       }).ToListAsync();

            return res;
        }
    }
}
