using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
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

            var res = new ResListOrderDObj
            {
                ListOrderDObj = orderDetails.Select(d => new OrderDObj()
                {
                    OrderDId = d.OrderDId,
                    OrderHId = d.OrderHId,
                    ProductId = d.ProductId,
                    Qty = d.Qty,
                    Subtotal = d.SubTotal,
                    Notes = d.Notes
                }).ToList()
            };

            return res;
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
            //res.ListOrderDObj = await (from od in context.OrderD
            //                           join oh in context.OrderH on od.OrderHId equals oh.OrderHId
            //                           join c in context.Cust on oh.CustId equals c.CustId
            //                           join p in context.Product on od.ProductId equals p.ProductId
            //                           where oh.OrderNo == req.Code
            //                           select new OrderDObj
            //                           {
            //                               CustId = c.CustId,   
            //                               CustFullName = c.CustFullName,
            //                               IdNo = c.IdNo,
            //                               OrderDId = od.OrderDId,
            //                               OrderHId = od.OrderHId,
            //                               OrderDt = oh.OrderDt,
            //                               ProductId = od.ProductId,
            //                               ProductName = p.ProductName,
            //                               Price = p.Price,
            //                               Qty = od.Qty,
            //                               Subtotal = od.SubTotal,
            //                               Notes = od.Notes,
            //                           }).ToListAsync();

            var query = await (from oh in context.OrderH
                               join c in context.Cust on oh.CustId equals c.CustId
                               where oh.OrderNo == req.Code
                               select new ResListOrderDObj
                               {
                                   CustId = c.CustId,
                                   CustFullName = c.CustFullName,
                                   IdNo = c.IdNo,
                                   OrderDt = oh.OrderDt,
                                   // Use a sub-query to populate the list of details
                                   ListOrderDObj = (from od in context.OrderD
                                                    join p in context.Product on od.ProductId equals p.ProductId
                                                    where od.OrderHId == oh.OrderHId
                                                    select new OrderDObj
                                                    {
                                                        OrderHId = od.OrderHId,
                                                        ProductId = od.ProductId,
                                                        ProductCode = p.ProductCode,
                                                        ProductName = p.ProductName,
                                                        Price = p.Price,
                                                        Qty = od.Qty,
                                                        Subtotal = od.SubTotal,
                                                        Notes = od.Notes
                                                    }).ToList()
                               }).FirstOrDefaultAsync();

            res = query;

            return res;
        }


    }
}
