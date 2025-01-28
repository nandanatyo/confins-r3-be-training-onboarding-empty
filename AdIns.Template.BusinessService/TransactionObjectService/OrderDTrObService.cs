using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderDTrObService : BaseService
    {
        private readonly TemplateContext context;

        public OrderDTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<OrderD> GetOrder_DByOrder_DId(ReqByIdObj req)
        {
            OrderD orderD = context.Order_D.Where(x => x.OrderDId == req.Id).FirstOrDefaultAsync().Result;

            return orderD;
        }
    }
}
