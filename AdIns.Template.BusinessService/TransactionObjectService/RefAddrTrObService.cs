using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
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
        public async Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj req)
        {
            RefAddr refAddr = context.RefAddr.Where(x => x.RefAddrId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;

            ResRefAddrObj res = new ResRefAddrObj();
            res.RefAddrId = refAddr.RefAddrId;
            res.AddrCode = refAddr.AddrCode;
            res.AddrName = refAddr.AddrName;
            return res;
        }

        public async Task<RefAddr> GetRefAddrByCode(ReqByCodeObj req)
        {
            RefAddr refAddr = context.RefAddr.Where(x => x.AddrCode == req.code).FirstOrDefaultAsync().Result;
            return refAddr;
        }

        public async Task<RefAddr> GetRefAddrByName(ReqByNameObj req)
        {
            RefAddr refAddr = context.RefAddr.Where(x => x.AddrName == req.name).FirstOrDefaultAsync().Result;
            return refAddr;
        }

        public async Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> res = new List<KeyValueObj>();

            res = (from r in context.RefAddr
                   select new KeyValueObj
                   {
                       Key = r.RefAddrId,
                       Value = r.AddrName,
                   }).ToList();

            return res;
        }
    }
}
