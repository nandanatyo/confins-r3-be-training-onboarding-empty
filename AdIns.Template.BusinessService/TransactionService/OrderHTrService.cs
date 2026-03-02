using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.OrderH;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderHTrService : BaseService, IOrderHTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IOrderHTrObService iOrderHTrObService;

        public OrderHTrService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IOrderHTrObService iOrderHTrObService
            ): base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderHTrObService = iOrderHTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrderH(ReqAddOrderHObj request)
        {
            string prefix = "ODR";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string postfix = context.OrderH.LastOrDefault().OrderNo.PadRight(3);

            OrderH newOrderH = new OrderH();
            newOrderH.CustId = request.CustId;
            newOrderH.OrderNo = $"{prefix}{datePart}{postfix}";
            newOrderH.TotalAmout = request.TotalAmout;

            try
            {
                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
