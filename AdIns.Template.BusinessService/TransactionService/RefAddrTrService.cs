using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RefAddrTrService : BaseService, IRefAddrTrService 
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefAddrTrObService iRefAddrTrObService;
        public RefAddrTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRefAddrTrObService iRefAddrTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<RefAddr> AddRefAddress(ReqAddRefAddrObj request)
        {
            ReqByCodeObj req = new ReqByCodeObj()
            {
                Code = request.RefAddrCode,
            };

            RefAddrObj isExist = iRefAddrTrObService.GetRefAddressByCode(req).Result;

            if (isExist != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            RefAddr newRefAddr = new RefAddr()
            {
                RefAddrCode = request.RefAddrCode,
                RefAddrName = request.RefAddrName,
            };

            await repository.AddAsync(newRefAddr);
            await repository.SaveChangesAsync();

            return newRefAddr;
        }
    }
}
