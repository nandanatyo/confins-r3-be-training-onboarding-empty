using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.DTO.Response.refaddress;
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
    public class RefAddressTrObService : BaseService, IRefAddressTrObService
    {
        private readonly TemplateContext context;

        public RefAddressTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResRefAddressObj> GetRefAddressById(ReqByIdObj req)
        {
            RefAddr refaddr = context.RefAddr.Where(x => x.RefAddrId == req.Id).AsNoTracking().FirstOrDefaultAsync().Result;

            ResRefAddressObj res = new ResRefAddressObj();
            res.RefAddrId = refaddr.RefAddrId;
            res.RefAddrCode = refaddr.RefAddrCode;
            res.RefAddrName = refaddr.RefAddrName;

            return res;
        }


        public async Task<RefAddr> GetRefAddrByCode(string RefAddrCode)
        {
            RefAddr refaddr = context.RefAddr.Where(x => x.RefAddrCode == RefAddrCode).FirstOrDefaultAsync().Result;

            return refaddr;
        }


        public async Task<RefAddr> GetRefAddrByName (ReqByNameObj req)
        {
            RefAddr refaddr = context.RefAddr.Where(x => x.RefAddrName == req.Name).FirstOrDefaultAsync().Result;

            return refaddr;
        }

        public async Task<ResRefAddressListObj> GetAllCategories()
        {
            ResRefAddressListObj res = new ResRefAddressListObj();

            res.ListRefAddressobj = (from r in context.RefAddr select new ResRefAddressObj
            {
                RefAddrId = r.RefAddrId,
                RefAddrCode = r.RefAddrCode,
                RefAddrName = r.RefAddrName
            }
            ).ToList();

            return res;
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
