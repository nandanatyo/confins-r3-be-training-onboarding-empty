using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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

        public RefAddrTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IRefAddrTrObService iRefAddrTrObService, IHttpContextAccessor iHttpContextAccessor)
        : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRefAddr(ReqAddEditRefAddrObj req)
        {
            
            // Check if RefAddr exists
            ReqByCodeObj reqByCode = new ReqByCodeObj() { Code = req.RefAddrCode };
            RefAddr refAddr = await context.RefAddr.Where(x => x.RefAddrCode == req.RefAddrCode).FirstOrDefaultAsync();

            if (refAddr == null)
            {
                RefAddr newRefAddr = new RefAddr()
                {
                    RefAddrCode = req.RefAddrCode,
                    RefAddrName = req.RefAddrName,
                };
                await repository.AddAsync(newRefAddr);
            }
            else
            {
                refAddr.RefAddrName = req.RefAddrName;
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefAddr(ReqByCodeObj req)
        {
            RefAddr refAddr = iRefAddrTrObService.GetRefAddrByRefAddrCode(req).Result;
            if (refAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REF_ADDR_CODE_NOT_FOUND, new[]
                { req.Code });
            }

            repository.Remove(refAddr);
            await repository.SaveChangesAsync();
        }
    }
}
