using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderHTrObjService : BaseService, IOrderHTrObjService
    {
        private readonly TemplateContext context;

        public OrderHTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<OrderH> GetOrderHByOrderNo(ReqByNameObj request)
        {
            OrderH orderH = context.OrderH.Where(a => a.OrderNo == request.Name).FirstOrDefaultAsync().Result;
            return orderH;
        }

        public async Task<OrderH> GetOrderHByOrderHId(DTO.Request.General.ReqByIdObj request)
        {
            OrderH orderH = context.OrderH.Where(a => a.OrderHId == request.Id).FirstOrDefaultAsync().Result;
            return orderH;
        }
    }
}

