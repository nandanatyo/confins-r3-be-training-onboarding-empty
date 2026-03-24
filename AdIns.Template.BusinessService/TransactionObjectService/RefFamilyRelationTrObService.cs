using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.FamilyRelation;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefFamilyRelationTrObService : BaseService, IRefFamilyRelationTrObService
    {
        private readonly TemplateContext context;

        public RefFamilyRelationTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<ResFamilyRelationListObj> GetAllFamilyRelation()
        {
            var data = await context.RefFamilyRelation
                .Where(x => x.IsActive)
                .ToListAsync();

            return new ResFamilyRelationListObj
            {
                FamilyRelations = data.Select(x => new ResFamilyRelationObj
                {
                    RefFamilyRelationId = x.RefFamilyRelationId,
                    FamilyRelationName = x.FamilyRelationName
                }).ToList()
            };
        }
    }
}