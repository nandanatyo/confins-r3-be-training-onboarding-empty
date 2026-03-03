using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public class RefAddrTrObService : BaseService, IRefAddrTrObService
    {
        private readonly TemplateContext context;

        public RefAddrTrObService(TemplateContext context, IHttpContextAccessor
            httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj req)
        {
            RefAddr refAddr = context.Ref_Addr.Where(x => x.RefAddrId ==
            req.Id).AsNoTracking().FirstOrDefaultAsync().Result;


            ResRefAddrObj res = new ResRefAddrObj();
            res.RefAddrId = refAddr.RefAddrId;
            res.RefAddrName = refAddr.RefAddrName;
            res.RefAddrCode = refAddr.RefAddrCode;
            return res;
        }
        public async Task<RefAddr> GetRefAddrByName(ReqByNameObj req)
        {
            RefAddr RefAddr = context.Ref_Addr.Where(x => x.RefAddrName == req.Name).FirstOrDefault();
            return RefAddr;
        }

        public async Task<ResRefAddrListObj> GetAllRefAddr()
        {
            ResRefAddrListObj res = new ResRefAddrListObj();

            res.ListRefAddrobj = (from c in context.Ref_Addr
                                  select new ResRefAddrObj
                                  {
                                      RefAddrId = c.RefAddrId,
                                      RefAddrName = c.RefAddrName,
                                      RefAddrCode = c.RefAddrCode,
                                  }).ToList();
            return res;
        }

        public async Task<RefAddr> GetRefAddrByCode(ReqByCodeObj req)
        {
            RefAddr RefAddr = context.Ref_Addr.Where(x => x.RefAddrName == req.Code)
                .FirstOrDefault();
            return RefAddr;
        }

       
    }
}
        