using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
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

        public async Task<ResOrderHListObj> GetListOrderHByCustId(ReqByIdObj request)
        {
            ResOrderHListObj res = new ResOrderHListObj();

            res.ListOrderHs = (from oh in context.OrderH
                               where oh.CustId == request.id
                               select new ResOrderHObj
                               {
                                   OrderHId = oh.OrderHId,
                                   CustId = oh.CustId,
                                   OrderNo = oh.OrderNo,
                                   TotalAmount = oh.TotalAmount,
                                   OrderDt = oh.OrderDt,
                                   //ListOrderDs = (from od in context.OrderD
                                   //               where od.OrderHId == oh.OrderHId
                                   //               select new ResOrderDObj
                                   //               {
                                   //                   OrderDId = od.OrderDId,
                                   //                   OrderHId = od.OrderHId,
                                   //                   ProductId = od.ProductId,
                                   //                   Qty = od.Qty,
                                   //                   Subtotal = od.Subtotal
                                   //               }).ToList()
                               }).ToList();
            return res;
        }

        public async Task<ResOrderHObj> GetOrderHByNo(ReqByCodeObj request)
        {
            var res = (from oh in context.OrderH
                       join c in context.Cust
                       on oh.CustId equals c.CustId
                       where oh.OrderNo == request.code
                       select new ResOrderHObj
                       {
                           OrderHId = oh.OrderHId,
                           CustId = oh.CustId,
                           IdNo = c.IdNo,
                           OrderNo = oh.OrderNo,
                           CustFullName = c.CustFullName,
                           TotalAmount = oh.TotalAmount,
                           OrderDt = oh.OrderDt,
                           //ListOrderDs = (from od in context.OrderD
                           //               join p in context.Product
                           //               on od.ProductId equals p.ProductId
                           //               where od.OrderHId == oh.OrderHId
                           //               select new ResOrderDObj
                           //               {
                           //                   OrderDId = od.OrderDId,
                           //                   OrderHId = od.OrderHId,
                           //                   ProductId = od.ProductId,
                           //                   ProductName = p.ProductName,
                           //                   Price = p.Price,
                           //                   Qty = od.Qty,
                           //                   Subtotal = od.Subtotal
                           //               }).ToList()
                       }).AsNoTracking().FirstOrDefault();

            return res;
        }
        public async Task<ResOrderDListObj> GetOrderDByHNo(ReqByCodeObj request)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderNo == request.code).FirstOrDefault();

            ResOrderDListObj res = new ResOrderDListObj();
            res.ListOrderD = (from od in context.OrderD
                              join p in context.Product
                              on od.ProductId equals p.ProductId
                              where od.OrderHId == orderH.OrderHId
                              select new ResOrderDObj
                              {
                                  OrderDId = od.OrderDId,
                                  OrderHId = od.OrderHId,
                                  ProductId = od.ProductId,
                                  ProductCode = p.ProductCode,
                                  ProductName = p.ProductName,
                                  Price = p.Price,
                                  Qty = od.Qty,
                                  Notes = od.Notes,
                                  Subtotal = od.Subtotal
                              }).ToList();

            return res;
        }

        public async Task<OrderH> GetOrderHByCode(ReqByCodeObj req)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderNo == req.code).FirstOrDefaultAsync().Result;

            return orderH;
        }
    }
}
