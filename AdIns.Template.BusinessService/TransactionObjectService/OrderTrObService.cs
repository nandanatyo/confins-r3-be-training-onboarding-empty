using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
        public OrderTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResGenerateOrderNoObj> GenerateOrderNo()
        {
            OrderH lastOrder = context.OrderH.AsNoTracking().LastOrDefaultAsync().Result;
            string datePart = DateTime.Now.ToString("yyMMdd");
            string idPart = lastOrder.OrderHId.ToString("D3");
            return new ResGenerateOrderNoObj()
            {
                OrderNo = $"ORD{datePart}{idPart}"
            };
        }

        public async Task<OrderH> GetOrderHById(ReqByIdObj req)
        {
            OrderH order = context.OrderH.Where(x => x.OrderHId == req.Id).AsNoTracking().FirstOrDefaultAsync().Result;
            return order != null ? order : null;
        }
    }
}
