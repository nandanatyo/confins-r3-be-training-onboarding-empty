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

        public async Task<ResOrderDListObj> GetListOrderDByCustId(ReqByIdObj req)
        {
            ResOrderDListObj res = new()
            {
                ListOrderDs = (from od in context.OrderD
                               join p in context.Product
                                on od.ProductId equals p.ProductId
                               join oh in context.OrderH on od.OrderHId equals oh.OrderHId
                               join c in context.Category on p.CategoryId equals c.CategoryId
                               where oh.CustId == req.Id
                               select new ResOrderDObj
                               {
                                   Notes = od.Notes,
                                   Qty = od.Qty,
                                   Subtotal = od.Subtotal,
                                   Product = new ResProductObj
                                   {
                                       ProductId = p.ProductId,
                                       ProductCode = p.ProductCode,
                                       ProductName = p.ProductName,
                                       Stock = p.Stock,
                                       Price = p.Price,
                                       CategoryName = c.CategoryName
                                   }
                               }).ToList()
            };
            return res;
        }

        public async Task<OrderH> GetOrderHById(ReqByIdObj req)
        {
            OrderH order = context.OrderH.Where(x => x.OrderHId == req.Id).AsNoTracking().FirstOrDefaultAsync().Result;
            return order != null ? order : null;
        }
    }
}
