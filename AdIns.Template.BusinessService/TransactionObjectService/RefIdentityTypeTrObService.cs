using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.identity_type;
using AdIns.Template.DTO.Response.ref_addr;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefIdentityTypeTrObService : BaseService, IRefIdentityTypeTrObService
    {
        private readonly TemplateContext context;

        public RefIdentityTypeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefIdentityTypeObj> GetRefIdentityType()
        {
            ResListRefIdentityTypeObj res = new ResListRefIdentityTypeObj();

            res.ListIdentityType = (from r in context.RefIdentityType
                                    select new ResRefIdentityTypeObj
                                    {
                                        RefIdentityTypeId = r.RefIdentityTypeId,
                                        IdentityTypeCode = r.IdentityTypeCode,
                                        IdentityTypeName = r.IdentityTypeName,
                                    }).ToList();
            return res;
        }
    }
}