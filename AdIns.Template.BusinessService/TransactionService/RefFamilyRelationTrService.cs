using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefFamilyRelation;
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
    public class RefFamilyRelationTrService : BaseService, IRefFamilyRelationTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;

        public RefFamilyRelationTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IRefFamilyRelationTrObService iRefFamilyRelationTrObService, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefFamilyRelation(ReqAddRefFamilyRelationObj req)
        {
            // Check duplicate Family Relation Name
            RefFamilyRelation existedRelationName = await context.RefFamilyRelation.Where(x => x.FamilyRelationName == req.FamilyRelationName)
                .FirstOrDefaultAsync();

            if (existedRelationName != null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.DUPL_FAMILY_RELATION_NAME,
                    new[] { req.FamilyRelationName });
            }

            RefFamilyRelation newRelation = new RefFamilyRelation()
            {
                FamilyRelationName = req.FamilyRelationName,
                IsActive = req.IsActive,
            };

            await repository.AddAsync(newRelation);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefFamilyRelation(ReqByIdObj req)
        {
            RefFamilyRelation refFamilyRelation = await context.RefFamilyRelation
                .AsNoTracking().FirstOrDefaultAsync(x => x.RefFamilyRelationId == req.Id);
            if (refFamilyRelation == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REF_FAMILY_RELATION_NOT_FOUND, new[]
                { req.Id }.ToString());
            }

            repository.Remove(refFamilyRelation);
            await repository.SaveChangesAsync();
        }
    }
}
