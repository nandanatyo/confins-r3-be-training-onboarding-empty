using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Res.FamilyRelation;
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
        public RefFamilyRelationTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefFamilyRelationObj> GetAllRefFamilyRelations()
        {
            ResListRefFamilyRelationObj res = new ResListRefFamilyRelationObj();

            res.ListFamilyRelationsObj = await (from rf in context.RefFamilyRelation
                                             select new ResRefFamilyRelationObj
                                             {
                                                 RefFamilyRelationId = rf.RefFamilyRelationId,
                                                 FamilyRelationName = rf.FamilyRelationName,
                                                 IsActive = rf.IsActive
                                             }).AsNoTracking().ToListAsync();

            return res;
        }
    }
}
