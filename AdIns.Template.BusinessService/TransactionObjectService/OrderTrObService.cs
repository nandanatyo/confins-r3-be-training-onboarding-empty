using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
        public OrderTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            // Order Header

            ResListOrderDObj res = await (from oh in context.Order_H
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       where oh.OrderNo == req.code
                                       select new ResListOrderDObj
                                       {
                                           OrderNo = oh.OrderNo,
                                           OrderHId = oh.OrderHId,
                                           OrderDt = oh.OrderDt,
                                           TotalAmount = oh.TotalAmount,
                                           CustId = oh.CustId,
                                           CustFullName = c.CustFullName,
                                           IdNo = c.IdNo
                                       }).FirstOrDefaultAsync();

            // Order Details
            res.ListOrderDObj = await (from od in context.Order_D
                                       join oh in context.Order_H on od.OrderHId equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       join p in context.Product on od.ProductId equals p.ProductId
                                       where oh.OrderNo == req.code
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDId,
                                           OrderHId = od.OrderHId,
                                           ProductId = od.ProductId,
                                           ProductCode = p.ProductCode,
                                           Qty = od.Qty,
                                           Subtotal = od.Subtotal,
                                           Notes = od.Notes,
                                           ProductName = p.ProductName,
                                           Price = p.Price
                                       }).ToListAsync();

            return res;
        }
    }
}
