using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Foundation.DTO.Response.RefCustAddrAttr;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefAddrTrObjService : BaseService, IRefAddrTrObjService
    {
        private readonly TemplateContext context;

        public RefAddrTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj request)
        {
            RefAddr refAddr = context.RefAddr.Where(a => a.RefAddrId == request.Id).AsNoTracking().FirstOrDefaultAsync().Result;
            ResRefAddrObj response = new ResRefAddrObj();
            response.RefAddrId = refAddr.RefAddrId;
            response.RefAddrName = refAddr.RefAddrName;
            response.RefAddrCode = refAddr.RefAddrCode;

            return response;
        }

        public async Task<RefAddr> GetRefAddrByName(ReqByNameObj request)
        {
            RefAddr response = context.RefAddr.Where(a => a.RefAddrName == request.Name).FirstOrDefaultAsync().Result;
            return response;
        }

        public async Task<ResRefAddrListObj> GetAllRefAddr()
        {
            ResRefAddrListObj response = new ResRefAddrListObj();
            response.ListRefAddr = (from a in context.RefAddr
                                    select new ResRefAddrObj
                                    { 
                                        RefAddrId = a.RefAddrId,
                                        RefAddrName = a.RefAddrName,
                                        RefAddrCode = a.RefAddrCode
                                    }).ToList();

            return response;
        }
    }
}
