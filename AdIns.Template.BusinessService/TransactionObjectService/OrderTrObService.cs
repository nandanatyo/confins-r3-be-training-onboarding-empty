using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.OrderD;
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
        public async Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();
            var query = await (from oh in context.OrderH
                                join c in context.Cust on oh.CustId equals c.CustId
                                where oh.OrderNo == req.code
                                select new
                                {
                                    OrderH = oh,
                                    CustomerName = c.CustFullName,
                                    IdNo = c.IdNo
                                }).AsNoTracking().FirstOrDefaultAsync();


            res.OrderDt = query.OrderH.OrderDT;
            res.CustName = query.CustomerName;
            res.TotalAmount = query.OrderH.TotalAmount;
            res.OrderHId = query.OrderH.OrderHId;
            res.CustId = query.OrderH.CustId;
            res.OrderNo = query.OrderH.OrderNo;
            res.IdNo = query.IdNo;

            res.ListOrderDObj = await (from od in context.OrderD
                                       join oh in context.OrderH on od.OrderHID equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       join p in context.Product on od.ProductID equals p.ProductId
                                       where oh.OrderNo == req.code
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDID,
                                           OrderHId = od.OrderHID,
                                           ProductId = od.ProductID,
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
