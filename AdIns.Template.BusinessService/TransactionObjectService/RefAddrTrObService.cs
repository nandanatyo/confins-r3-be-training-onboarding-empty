using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.RefAddr;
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
    public class RefAddrTrObService : BaseService, IRefAddrTrObService
    {
        private readonly TemplateContext context;

        public RefAddrTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResListRefAddrObj> GetAllRefAddrList()
        {
            ResListRefAddrObj res = new ResListRefAddrObj();
            res.ListRefAddr = (from r in context.RefAddr
                               select new RefAddrObj
                               {
                                   RefAddrId = r.RefAddrId,
                                   RefAddrCode = r.RefAddrCode,
                                   RefAddrName = r.RefAddrName,
                               }).AsNoTracking().ToList();
            return res;
        }

        public async Task<RefAddr> GetRefAddrByRefAddrCode(ReqByCodeObj req)
        {
            var result = context.RefAddr.Where(x => x.RefAddrCode == req.Code)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.REF_ADDR_CODE_NOT_FOUND,
                    new[] { req.Code });
            }

            return await Task.FromResult(result);
        }

        public async Task<RefAddr> GetRefAddrByRefAddrId(ReqByIdObj req)
        {
            var result = context.RefAddr.Where(x => x.RefAddrId == req.id)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.REF_ADDR_ID_NOT_FOUND,
                    new[] { req.id.ToString() });
            }

            return await Task.FromResult(result);
        }

        public async Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> res = new List<KeyValueObj>();

            res = (from r in context.RefAddr
                   select new KeyValueObj
                   {
                       Key = r.RefAddrId,
                       Value = r.RefAddrName,
                   }).ToList();

            return res;
        }

    }
}
