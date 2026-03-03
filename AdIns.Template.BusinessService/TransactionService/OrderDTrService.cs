using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderDTrService : BaseService, IOrderDTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOrderDTrObjService iOrderDTrObjService;

        public OrderDTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor, Func<BaseDbContext, IRepository> _repository, IOrderDTrObjService _iOrderDTrObjService) : base(_iHttpContextAccessor)
        {
            this.context = _context;
            this.repository = _repository(context);
            this.iOrderDTrObjService = _iOrderDTrObjService;
        }
    }
}