using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.RefAddress;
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

        public RefAddressTrObService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<RefAddr> GetRefAddrByName(ReqByNameObj request)
        {
            RefAddr refAddr = context.RefAddr.Where(x => x.RefAddrName == request.Name)
                .FirstOrDefaultAsync().Result;

            return refAddr;
        }

        public async Task<ResRefAddressObj> GetRefAddressById(ReqByIdObj request)
        {
            RefAddr refAddr = context.RefAddr.Where(x => x.RefAddrId == request.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            ResRefAddressObj res = new()
            {
                RefAddressId = refAddr.RefAddrId,
                RefAddressCode = refAddr.RefAddrCode,
                RefAddressName = refAddr.RefAddrName,
            };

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
