using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefFamilyRelationTrObService: BaseService, IRefFamilyRelationTrObService
    {
        private TemplateContext context;
        public RefFamilyRelationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            :base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<List<KeyValueObj>> GetListKeyValueRefFamilyRelationKeyValue()
        {
            List<KeyValueObj> res = new List<KeyValueObj>();

            res = (from r in context.RefFamilyRelation
                   select new KeyValueObj
                   {
                       Key = r.RefFamilyRelationId,
                       Value = r.FamilyRelationName,
                   }).ToList();

            return res;
        }
    }
}
