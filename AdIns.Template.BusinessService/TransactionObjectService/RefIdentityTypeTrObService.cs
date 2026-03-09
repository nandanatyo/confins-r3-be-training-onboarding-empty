using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefIdentityType;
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
    public class RefIdentityTypeTrObService : BaseService, IRefIdentityTypeTrObService
    {
        private readonly TemplateContext context;
        public RefIdentityTypeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<RefIdentityType> GetRefIdentityTypeByRefIdentityTypeCode(ReqByCodeObj req)
        {
            var result = context.RefIdentityType.Where(x => x.IdentityTypeCode == req.Code).FirstOrDefaultAsync().Result;
            return result;

        }

        public async Task<ResListRefIdentityTypeObj> GetAllRefIdentityTypeList()
        {
            ResListRefIdentityTypeObj res= new ResListRefIdentityTypeObj();
            res.ListProduct = (from b in context.RefIdentityType
                               select new RefIdentityTypeObj
                               {
                                   RefIdentityTypeId = b.RefIdentityTypeId,
                                   IdentityTypeCode = b.IdentityTypeCode,
                                   IdentityTypeName = b.IdentityTypeName
                               }).AsNoTracking().ToList();
            return res;
        }

    }
}
