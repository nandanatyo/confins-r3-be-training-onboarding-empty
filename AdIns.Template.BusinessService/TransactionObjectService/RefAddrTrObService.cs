using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.DataModel.Generic;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public RefAddrTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj req)
        {
            RefAddr refAddr = context.RefAddr
                .Where(x => x.RefAddrId == req.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            if (refAddr != null) {
                ResRefAddrObj res = new()
                {
                    RefAddrId = refAddr.RefAddrId,
                    RefAddrCode = refAddr.RefAddrCode,
                };
                return res;
            }
            return null;
        }

        public async Task<RefAddr> GetRefAddrByCode(ReqByCodeObj req)
        {
            RefAddr refAddr = context.RefAddr
                .Where(x => x.RefAddrCode == req.Code)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            return refAddr != null ? refAddr : null;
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
