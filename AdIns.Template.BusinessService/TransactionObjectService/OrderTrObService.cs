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
        public OrderTrObService(TemplateContext context
            , IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListOrderDObj> GetListOrderDByCustId(ReqByIdObj request)
        {
            var orderDetails = await context.OrderD
                .Include(x => x.OrderHo)
                .Where(x => x.OrderHo.CustId == request.id)
                .AsNoTracking()
                .ToListAsync();

            var res = new ResListOrderDObj
            {
                ListOrderDObj = orderDetails.Select(d => new OrderDObj()
                {
                    OrderDId = d.OrderDId,
                    OrderHId = d.OrderHId,
                    ProductId = d.ProductId,
                    Qty = d.Qty,
                    Subtotal = d.Subtotal,
                    Notes = d.Notes
                }).ToList()
            };

            return res;
        }

        public async Task<ResOrderObj> GetOrderAndOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderNo == req.Code)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            if (orderH == null)
            {
                return null;
            }

            var newListOrderD = (from od in context.OrderD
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
                                     Subtotal = od.Subtotal,
                                     Notes = od.Notes,
                                 }).AsNoTracking().ToListAsync().Result;

            ResOrderObj res = new ResOrderObj()
            {
                OrderHId = orderH.OrderHId,
                CustId = orderH.CustId,
                OrderNo = orderH.OrderNo,
                OrderDt = orderH.OrderDt,
                TotalAmount = orderH.TotalAmount,
                ListOrderD = newListOrderD.Select(d => new OrderDObj()
                {
                    OrderDId = d.OrderHId,
                    OrderHId = d.OrderHId,
                    ProductId = d.ProductId,
                    ProductName = d.ProductName,
                    Price = d.Price,
                    Qty = d.Qty,
                    Subtotal = d.Subtotal,
                    Notes = d.Notes,
                }).ToList()
            };

            return res;
        }

        public async Task<ResOrderHObj> GetOrderById(ReqByIdObj request)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderHId == request.id)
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
                                           Subtotal = od.Subtotal,
                                           Notes = od.Notes,
                                       }).ToListAsync();

            return res;
        }
    }
}
