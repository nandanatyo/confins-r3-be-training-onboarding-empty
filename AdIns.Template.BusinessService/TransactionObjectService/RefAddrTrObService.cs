using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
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
        public RefAddrTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }
        public async Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj Req)
        {
            var refAddr = await context.RefAddr.Where(x => x.RefAddrId == Req.id).AsNoTracking().FirstOrDefaultAsync();

            return new ResRefAddrObj
            {
                RefAddrId = refAddr.RefAddrId,
            };
        }
        public async Task<RefAddr> GetRefAddrByName(ReqByNameObj Req)
        {
            var refAddr = await context.RefAddr.Where(x => x.RefAddrName == Req.name).AsNoTracking().FirstOrDefaultAsync();

            return refAddr;
        }
        public async Task<RefAddr> GetRefAddrByCode(ReqByCodeObj Req)
        {
            var refAddr = await context.RefAddr.Where(x => x.RefAddrCode == Req.code).AsNoTracking().FirstOrDefaultAsync();

            return refAddr;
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
