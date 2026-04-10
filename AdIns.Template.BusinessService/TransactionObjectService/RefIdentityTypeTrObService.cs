using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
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
        public async Task<ResListRefIdentityTypeObj> GetAllRefIdentityTypeList()
        {
            ResListRefIdentityTypeObj res = new ResListRefIdentityTypeObj();
            res.ListRefIdentityType = (from r in context.RefIdentityType
                               select new RefIdentityTypeObj
                               {
                                   RefIdentityTypeId = r.RefIdentityTypeId,
                                   IdentityTypeCode = r.RefIdentityTypeCode,
                                   IdentityTypeName = r.RefIdentityTypeName,
                               }).AsNoTracking().ToList();
            return res;
        }

        public async Task<RefIdentityType> GetRefIdentityTypeByRefIdentityTypeCode(ReqByCodeObj req)
        {
            var result = context.RefIdentityType.Where(x => x.RefIdentityTypeCode == req.Code)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.IDENTITY_TYPE_CODE_NOT_FOUND,
                    new[] { req.Code });
            }

            return await Task.FromResult(result);
        }

        public async Task<RefIdentityType> GetRefIdentityTypeByRefIdentityTypeId(ReqByIdObj req)
        {
            var result = context.RefIdentityType.Where(x => x.RefIdentityTypeId == req.id)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.IDENTITY_TYPE_ID_NOT_FOUND,
                    new[] { req.id.ToString() });
            }

            return await Task.FromResult(result);
        }
    }
}
