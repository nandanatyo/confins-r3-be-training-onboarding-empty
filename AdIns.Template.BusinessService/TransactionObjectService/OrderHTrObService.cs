using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.Mapping;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderHTrObService : BaseService, IOrderHTrObService
    {
        private readonly TemplateContext context;

        public OrderHTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<OrderH> GetOrder_HByOrder_HId(ReqByIdObj req)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderHId == req.Id).FirstOrDefaultAsync().Result;

            return orderH;
        }
        public async Task<OrderH> GetOrder_HByOrder_No(ReqByOrderNoObj req)
        {
            OrderH orderH = context.OrderH.Where(x => x.OrderNo == req.OrderNo).FirstOrDefaultAsync().Result;

            return orderH;
        }



    }
}
