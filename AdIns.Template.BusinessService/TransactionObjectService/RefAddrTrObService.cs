using AdIns.Core.Service;
using AdIns.DataModel.Approval;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.RefAddr;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using ReqByIdObj = AdIns.Template.DTO.Request.general.ReqByIdObj;
using AdIns.Template.DTO.Response.Refaddr;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefAddrTrObService : BaseService, IRefAddrTrObService
    {
        private readonly TemplateContext context;

        public RefAddrTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccesor) : base(iHttpContextAccesor)
        {
            this.context = context;
        }

        public async Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj req)
        {
            RefAddr refaddr = context.RefAddr.Where(x => x.RefAddrId == req.id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            ResRefAddrObj res = new ResRefAddrObj();
            res.RefAddrId = refaddr.RefAddrId;
            res.RefAddrName = refaddr.RefAddrName;
            
            return res;
        }

        public async Task<RefAddr> GetRefAddrByName(ReqByNameObj req)
        {
            RefAddr refaddr = context.RefAddr.Where(x => x.RefAddrName == req.name).FirstOrDefaultAsync().Result;
            return refaddr;
        }

        public async Task<ResRefAddrListObj> GetAllRefAddrs()
        {
            ResRefAddrListObj res = new ResRefAddrListObj();

            res.ListRefaddrObj = (from c in context.RefAddr
                                   select new ResRefAddrObj
                                   {
                                       RefAddrId = c.RefAddrId,
                                       RefAddrName = c.RefAddrName,
                                   }).ToList();
            return res;
        }
    }
}
