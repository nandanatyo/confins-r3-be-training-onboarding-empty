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
    }
}
