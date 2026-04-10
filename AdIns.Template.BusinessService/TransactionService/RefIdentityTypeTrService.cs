using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefIdentityType;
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
    public class RefIdentityTypeTrService : BaseService, IRefIdentityTypeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefIdentityTypeTrObService iRefIdentityTypeTrObService;

        public RefIdentityTypeTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IRefIdentityTypeTrObService iRefIdentityTypeTrObService, IHttpContextAccessor iHttpContextAccessor)
        : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefIdentityTypeTrObService = iRefIdentityTypeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRefIdentityType(ReqAddEditRefIdentityTypeObj req)
        {

            // Check if RefIdentityType exists
            ReqByCodeObj reqByCode = new ReqByCodeObj() { Code = req.IdentityTypeCode };
            RefIdentityType refIdentityType = await context.RefIdentityType.Where(x => x.RefIdentityTypeCode == req.IdentityTypeCode).FirstOrDefaultAsync();

            if (refIdentityType == null)
            {
                RefIdentityType newRefIdentityType = new RefIdentityType()
                {
                    RefIdentityTypeCode = req.IdentityTypeCode,
                    RefIdentityTypeName = req.IdentityTypeName
                };
                await repository.AddAsync(newRefIdentityType);
            }
            else
            {
                refIdentityType.RefIdentityTypeName = req.IdentityTypeName;
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefIdentityType(ReqByCodeObj req)
        {
            RefIdentityType refIdentityType = iRefIdentityTypeTrObService.GetRefIdentityTypeByRefIdentityTypeCode(req).Result;
            if (refIdentityType == null)
            {
                throw new AdInsCustomException(ExceptionConstant.IDENTITY_TYPE_CODE_NOT_FOUND, new[]
                { req.Code });
            }

            repository.Remove(refIdentityType);
            await repository.SaveChangesAsync();
        }
    }
}
