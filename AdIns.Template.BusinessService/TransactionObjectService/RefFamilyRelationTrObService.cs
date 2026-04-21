using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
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

        public RefFamilyRelationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefFamilyRelationObj> GetAllRefFamilyRelation()
        {
            ResListRefFamilyRelationObj res = new()
            {
                ListRefFamilyRelation = (from f in context.RefFamilyRelation
                                         select new RefFamilyRelationObj
                                         {
                                             RefFamilyRelationId = f.RefFamilyRelationId,
                                             FamilyRelationName = f.FamilyRelationName,
                                             IsActive = f.IsActive,
                                         }).AsNoTracking().ToList()
            };
            return await Task.FromResult(res);
        }

        public async Task<ResRefFamilyRelationObj> GetRefFamilyRelationByFamilyRelationId(ReqByIdObj req)
        {
            RefFamilyRelation refFamilyRelation = await context.RefFamilyRelation.Where(x => x.RefFamilyRelationId == req.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (refFamilyRelation == null)
            {
                return null;
            }

            ResRefFamilyRelationObj res = new()
            {
                RefFamilyRelationId = refFamilyRelation.RefFamilyRelationId,
                FamilyRelationName = refFamilyRelation.FamilyRelationName,
                IsActive = refFamilyRelation.IsActive,
            };

            return res;
        }
    }
}
