using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderDTrObService : BaseService, IOrderDTrObService
    {
        private readonly TemplateContext context;
        public OrderDTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<OrderD> GetOrderDById (ReqByIdObj req)
        {
            OrderD orderD = context.OrderD.Where(x => x.OrderDId == req.id)
                .FirstOrDefaultAsync().Result;
            return orderD;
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
