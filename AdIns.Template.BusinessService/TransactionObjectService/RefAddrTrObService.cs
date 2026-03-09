using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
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

        public RefAddrTrObService(TemplateContext context,IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RefAddr> GetRefAddrByRefAddrId(ReqByIdObj res)
        {
            var result = context.RefAddr.Where(x => x.RefAddrId == res.Id).FirstOrDefaultAsync().Result;
            return result;
        }

        public async Task<ResListRefAddrObj> GetAllRefAddrList()
        {
            ResListRefAddrObj result = new ResListRefAddrObj();
            result.ListRefAddr = (from p in context.RefAddr
                               select new RefAddrObj
                               {
                                   RefAddrId = p.RefAddrId,
                                   RefAddrCode = p.RefAddrCode,
                                   RefAddrName = p.RefAddrName,
                               }).AsNoTracking().ToList();
            return result;
        }
        
    }
}
