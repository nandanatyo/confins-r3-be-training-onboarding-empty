using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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

        public async Task<List<ResListOrderDObj>> GetListOrderDByCustId(ReqByIdObj request)
        {
            var orderDetails = await context.OrderD
                .Include(x => x.OrderHs)
                .Where(x => x.OrderHs.CustId == request.Id)
                .AsNoTracking()
                .ToListAsync();

            var res = orderDetails.Select(d => new ResListOrderDObj()
            {
                OrderDId = d.OrderDId,
                OrderHId = d.OrderHId,
                OrderNo = d.OrderHs.OrderNo,
                Qty = d.Qty,
                Notes = d.Notes,
                SubTotal = d.SubTotal
            }).ToList();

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
    }
}
