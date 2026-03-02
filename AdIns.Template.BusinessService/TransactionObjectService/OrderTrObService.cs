using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderTrObService : BaseService, IOrderTrObService
    {
        private readonly TemplateContext context;

        public OrderTrObService(TemplateContext context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<OrderH> getOrderHByOrderNo(ReqByOdrNo request)
        {
            return context.OrderH.Where(a => a.OrderNo == request.OdrNo).AsNoTracking().FirstOrDefaultAsync().Result;
        }
    }
}
