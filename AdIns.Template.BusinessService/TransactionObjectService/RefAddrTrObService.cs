using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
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

        public async Task<ResListRefAddrObj> GetRefAddress()
        {
            ResListRefAddrObj res = new ResListRefAddrObj();

            res.ListRefAddr = (from r in context.Ref_Addr
                                               select new RefAddrObj
                                               {
                                                   RefAddrId = r.RefAddrId,
                                                   RefAddrCode = r.RefAddrCode,
                                                   RefAddrName = r.RefAddrName,
                                               }).ToList();

            return res;
        }

        public async Task<RefAddrObj> GetRefAddressByCode(ReqByCodeObj req)
        {
            var refAddr = await Task.FromResult(
                (from r in context.Ref_Addr
                 where r.RefAddrCode == req.Code
                 select new RefAddrObj
                 {
                     RefAddrId = r.RefAddrId,
                     RefAddrCode = r.RefAddrCode,
                     RefAddrName = r.RefAddrName,
                 }).FirstOrDefault()
            );

            return refAddr;
        }


    }
}
