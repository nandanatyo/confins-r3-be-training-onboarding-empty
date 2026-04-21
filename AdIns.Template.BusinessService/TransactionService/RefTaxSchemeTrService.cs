using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefTaxScheme;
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
    public class RefTaxSchemeTrService : BaseService, IRefTaxSchemeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private IRefTaxSchemeTrObService iRefTaxSchemeTrObService;

        public RefTaxSchemeTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IRefTaxSchemeTrObService iRefTaxSchemeTrObService, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefTaxScheme(ReqAddRefTaxSchemeObj req)
        {
            // Check duplicate Ref Tax Scheme

            RefTaxScheme newRefTaxScheme = new RefTaxScheme()
            {
                ContractStatus = req.ContractStatus,
                ItemDesc = req.ItemDesc,
                ItemKey = req.ItemKey,
            };

            await repository.AddAsync(newRefTaxScheme);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefTaxScheme(ReqByIdObj req)
        {
            RefTaxScheme refTaxScheme = await context.RefTaxScheme
                .AsNoTracking().FirstOrDefaultAsync(x => x.RefTaxSchemeId == req.Id);
            if (refTaxScheme == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REF_TAX_SCHEME_NOT_FOUND, new[]
                { req.Id }.ToString());
            }

            repository.Remove(refTaxScheme);
            await repository.SaveChangesAsync();
        }
    }
}
