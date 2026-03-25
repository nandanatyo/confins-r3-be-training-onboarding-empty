using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.response.family;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class FamilyTrObService : BaseService, IFamilyTrObService
    {
        private readonly TemplateContext context;

        public FamilyTrObService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResRefFamilyRelationListObj> GetAllRefFamilyRelation()
        {
            var data = await context.RefFamilyRelations
                .AsNoTracking()
                .Where(x => x.IsActive == true)
                .Select(x => new ResRefFamilyRelationObj
                {
                    RefFamilyRelationId = x.RefFamilyRelationId,
                    FamilyRelationName = x.FamilyRelationName
                })
                .ToListAsync();

            return new ResRefFamilyRelationListObj
            {
                RefFamilyRelationList = data
            };
        }
    }
}