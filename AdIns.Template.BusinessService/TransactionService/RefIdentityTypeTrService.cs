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

        public RefIdentityTypeTrService(TemplateContext context, Func<BaseDbContext,IRepository> repository, IRefIdentityTypeTrObService iRefIdentityTypeTrObService, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefIdentityTypeTrObService = iRefIdentityTypeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRefIdentityType(ReqAddEditRefIdentityTypeObj req)
        {
            RefIdentityType identity = await context.RefIdentityType.Where(x => x.RefIdentityTypeId == req.RefIdentityTypeId).FirstOrDefaultAsync();
            if(identity == null)
            {
                //Insert Identity Type
                RefIdentityType refIdentityType = new RefIdentityType()
                {
                    RefIdentityTypeId = req.RefIdentityTypeId,
                    IdentityTypeCode = req.IdentityTypeCode,
                    IdentityTypeName = req.IdentityTypeName,
                };
                await repository.AddAsync(refIdentityType);
            }
            else
            {
                identity.RefIdentityTypeId =  req.RefIdentityTypeId;
                identity.IdentityTypeCode = req.IdentityTypeCode;
                identity.IdentityTypeName = req.IdentityTypeName;
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefIdentityType(ReqByCodeObj req)
        {
            RefIdentityType identity = iRefIdentityTypeTrObService.GetRefIdentityTypeByRefIdentityTypeCode(req).Result;
            if (identity == null) 
            {
                throw new AdInsCustomException(ExceptionConstant.REF_IDENTITY_TYPE_CODE_NOT_FOUND);
            }
            repository.Remove(identity);
            await repository.SaveChangesAsync();
        }

    }
}
