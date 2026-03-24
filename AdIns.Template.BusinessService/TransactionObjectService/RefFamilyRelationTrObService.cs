using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.FamilyRelation;
using AdIns.Template.DTO.Response.Reference;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefFamilyRelationTrObService: BaseService, IRefFamilyRelationTrObService
    {
        private readonly TemplateContext context;

        public RefFamilyRelationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListFamilyRelationObj> GetAllFamilyRelation()
        {
            ResListFamilyRelationObj res = new ResListFamilyRelationObj();

            res.ListFamilyRelation = await (from r in context.RefFamilyRelation
                                            select new ResFamilyRelationObj
                                            {
                                                RefFamilyRelationId = r.RefFamilyRelationId,
                                                FamilyRelationName = r.FamilyRelationName
                                            }).ToListAsync();

            return res;
        }
    }
}
