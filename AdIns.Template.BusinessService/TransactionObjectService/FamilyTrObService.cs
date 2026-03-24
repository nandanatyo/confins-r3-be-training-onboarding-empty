using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
    public class FamilyTrObService : BaseService, IFamilyTrObService
    {
        private readonly TemplateContext context;
        public FamilyTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<List<RefFamilyRelation>> GetListFamilyRelation()
        {
            return await context.RefFamilyRelation
                .Where(x => x.IsActive == true)
                .OrderBy(x => x.FamilyRelationName)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
