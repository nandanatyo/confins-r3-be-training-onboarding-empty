using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public async Task<ResAllRefFamilyRelationObj> GetAllRefFamilyRelation()
        {
            ResAllRefFamilyRelationObj res = new ResAllRefFamilyRelationObj();
            res.RefFamilyRelationObjList = await (
                from fr in context.RefFamilyRelation
                select new ResRefFamilyRelationObj
                {
                    RefFamilyRelationId= fr.RefFamilyRelationId,
                    FamilyRelationName= fr.FamilyRelationName,
                    IsActive= fr.IsActive
                }).ToListAsync();

            return res;
        }

        public async Task<RefFamilyRelation> GetRefFamilyRelationById(ReqByIdObj req)
        {
            RefFamilyRelation res = await context.RefFamilyRelation.Where(x => x.RefFamilyRelationId == req.Id).AsNoTracking().FirstOrDefaultAsync();
            
            return res;
        }
    }
}
