using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.FamilyRelation;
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
    public class RefFamilyRelationTrObService: BaseService, IRefFamilyRelationService
    {
        private readonly TemplateContext context;
        public RefFamilyRelationTrObService(TemplateContext templateContext,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = templateContext;
        }

        public async Task<List<ResRefFamilyRelationObj>> GetAll()
        {
            return await context.RefFamilyRelations
                .Select(x => new ResRefFamilyRelationObj
                {
                    RefFamilyRelationId = x.RefFamilyRelationId,
                    FamilyRelationName = x.FamilyRelationName
                })
                .ToListAsync();
        }
    }
}
