using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustAddr;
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
    public class CustTrObService : BaseService, ICustTrObService
    {
        private readonly TemplateContext context;

        public CustTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResCustByCustIdObj> GetCustByCustId(ReqByCustId req)
        {
            var cust = await context.Cust
                .Include(x => x.ReffIndentityTypes)
                .Include(x => x.CustAddrs)
                .ThenInclude(x => x.RefAddrs)
                .FirstOrDefaultAsync(x => x.CustId == req.CustId);

            if (cust == null)
            {
                return null;
            }

            var result = new ResCustByCustIdObj
            {
                CustId = cust.CustId,
                CustFullName = cust.CustFullName,
                IdNo = cust.IdNo,
                Gender = cust.Gender,
                IsMarried = cust.IsMarried,
                RefIdentityTypeId = cust.ReffIdentityTypeId,
                RefIdentityTypeName = cust.ReffIndentityTypes?.IdentityTypeName,
                CustAddrs = cust.CustAddrs?.Select(ca => new ResCustAddrObj
                {
                    CustAddrId = ca.CustAddrId,
                    RefAddrId = ca.ReffAddrId,
                    ReffAddrName = ca.RefAddrs?.ReffAddrName,
                    Address = ca.Address.ToString()
                }).ToList() ?? new List<ResCustAddrObj>(),
                RefAddrs = cust.CustAddrs?.Select(ca => ca.RefAddrs)
                    .Distinct()
                    .Select(ra => new ResRefAddrObj
                    {
                        RefAddrId = ra.RefAddrId,
                        ReffAddrCode = ra.ReffAddrCode,
                        ReffAddrName = ra.ReffAddrName
                    }).ToList() ?? new List<ResRefAddrObj>()
            };

            return result;
        }
        public async Task<Cust> GetCustByCustName(ReqByNameObj req)
        {
            Cust cust =  context.Cust
                .FirstOrDefaultAsync(x => x.CustFullName == req.Name).Result;
            return cust;
        }
    }   
}

