using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderHTrObService : BaseService, IOrderHTrObService
    {
        private readonly TemplateContext context;

        public OrderHTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<OrderH> GetOrderHById(ReqByIdObj reqId)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderHId == reqId.id)
                .FirstOrDefaultAsync().Result;
            return orderH;
        }

        public async Task<OrderH> GetOrderHByOrderNo(ReqByCodeObj req)
        {
            OrderH orderH = await context.OrderH.Where(x => x.OrderNo == req.Code)
                .FirstOrDefaultAsync();
            return orderH;
        }
    }
}
