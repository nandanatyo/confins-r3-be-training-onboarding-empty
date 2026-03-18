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
                Dob = cust.Dob,
                BankName = cust.BankName,
                BankBranch = cust.BankBranch,
                BankAccountNo = cust.BankAccountNo,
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

        public async Task<ResCustListObj> GetAllCust()
        {
            ResCustListObj res = new ResCustListObj();

            res.ListCustObj = await (
                from c in context.Cust
                join addr in context.CustAddr
                    on c.CustId equals addr.CustId into addrGroup
                select new ResCustByCustIdObj
                {
                    CustId = c.CustId,
                    CustFullName = c.CustFullName,
                    Dob = c.Dob,
                    BankName = c.BankName,
                    BankBranch = c.BankBranch,
                    BankAccountNo = c.BankAccountNo,
                    IdNo = c.IdNo,
                    Gender = c.Gender,
                    IsMarried = c.IsMarried,
                    RefIdentityTypeId = c.ReffIdentityTypeId,

                    CustAddrs = addrGroup.Select(a => new ResCustAddrObj
                    {
                        CustAddrId = a.CustAddrId,
                        RefAddrId = a.ReffAddrId,
                        Address = a.Address
                    }).ToList()
                }
            ).AsNoTracking().ToListAsync();

            return res;
        }

        public async Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req)
        {
            var customerData = await (from c in context.Cust
                                      join refType in context.RefIdentityType on c.ReffIdentityTypeId equals refType.RefIdentityTypeId into refTypeGroup
                                      from refType in refTypeGroup.DefaultIfEmpty()
                                      join addr in context.CustAddr on c.CustId equals addr.CustId into addrGroup
                                      where c.CustId == req.Id
                                      select new ResCustAndCustAddrObj
                                      {
                                          CustId = c.CustId,
                                          CustFullName = c.CustFullName,
                                          Dob = c.Dob,
                                          BankName = c.BankName,
                                          BankBranch = c.BankBranch,
                                          BankAccountNo = c.BankAccountNo,
                                          IdNo = c.IdNo,
                                          Gender = c.Gender,
                                          IsMarried = c.IsMarried,
                                          RefIdentityTypeId = refType.RefIdentityTypeId,
                                          RefIdentityTypeName = refType.IdentityTypeName,

                                          CustAddrs = addrGroup.Select(addr => new ResCustAddrObj
                                          {
                                              CustId = addr.CustId,
                                              RefAddrId = addr.ReffAddrId,
                                              Address = addr.Address
                                          }).ToList()
                                      }).AsNoTracking().FirstOrDefaultAsync();

            return customerData;
        }

        public async Task<Cust> GetCustByCustIdNo(ReqByIdNoObj req)
        {
            Cust cust = await context.Cust.Where(x => x.IdNo == req.IdNo).FirstOrDefaultAsync();

            return cust;
        }
    }   
}

