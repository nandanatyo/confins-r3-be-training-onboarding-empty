using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefFamilyRelationTrObService : BaseService, IRefFamilyRelationTrObService
    {
        private readonly TemplateContext context;
        public RefFamilyRelationTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<List<ResRefFamilyRelationObj>> GetAllFamilyRelations()
        {
            var refFamilyRelation = await context.RefFamilyRelation
               .Select(rfr => new ResRefFamilyRelationObj
               {
                   RefFamilyRelationId = rfr.RefFamilyRelationId,
                   FamilyRelationName = rfr.FamilyRelationName,
                   IsActive = rfr.IsActive,
               }).ToListAsync();

            return refFamilyRelation;
        }
    }
}
