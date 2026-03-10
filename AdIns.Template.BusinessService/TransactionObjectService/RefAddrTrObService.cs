using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.DTO.Response.ref_addr;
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

        public RefAddrTrObService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor): base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResRefAddrObj> GetRefAddrById (ReqByIdObj req)
        {
            Ref_Addr refaddr = context.Ref_Addr.Where(x => x.RefAddrId == req.id)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            ResRefAddrObj res = new ResRefAddrObj();
            res.RefAddrId = refaddr.RefAddrId;
            res.RefAddrCode = refaddr.RefAddrCode;
            res.RefAddrName = refaddr.RefAddrName;
            return res;
        }

        public async Task<Ref_Addr> GetRefAddrByName (ReqByNameObj req)
        {
            Ref_Addr refaddr = context.Ref_Addr.Where(x => x.RefAddrName == req.name)
               .FirstOrDefaultAsync().Result;
            return refaddr;
        }

        public async Task<ResRefAddrListObj> GetAllRefAddr()
        {
            ResRefAddrListObj res = new ResRefAddrListObj();

            res.ListRefAddrObj = (from c in context.Ref_Addr
                                  select new ResRefAddrObj
                                  {
                                      RefAddrId = c.RefAddrId,
                                      RefAddrCode = c.RefAddrCode,
                                      RefAddrName = c.RefAddrName
                                  }).ToList();
            return res;
        }

        public async Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> res = new List<KeyValueObj>();

            res = (from r in context.Ref_Addr
                   select new KeyValueObj
                   {
                       Key = r.RefAddrId,
                       Value = r.RefAddrName,
                   }).ToList();

            return res;
        }
    }
}
