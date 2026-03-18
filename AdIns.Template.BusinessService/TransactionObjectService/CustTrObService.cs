using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.CustAddr;
using AdIns.Template.DTO.Response.customer;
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
        public CustTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Cust> GetCustByFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.name)
                .FirstOrDefaultAsync().Result;
            return cust;
        }
        public async Task<Cust> GetCustByIdNo(ReqByCodeObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.code)
                .FirstOrDefaultAsync().Result;
            return cust;
        }

        public async Task<Cust> GetCustByCustId(ReqByIdObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustId == req.id)
                .FirstOrDefaultAsync().Result;
            return cust;
        }

        public async Task<Cust> GetCustByIdNo(ReqByIdNoObj req)
        {
            Cust cust = context.Cust.Where(x => x.IdNo == req.idNo)
                .FirstOrDefaultAsync().Result;
            return cust;
        }

        public async Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = new ResListCustAndCustAddrObj();
            res.ListCustAndCustAddrObj = await (
                from c in context.Cust
                join addr in context.Cust_Addr
                on c.CustId equals addr.CustId
                into addGroup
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
                    RefIdentityTypeId = c.RefIdentityTypeId,
                    CustAddrs = addGroup.Select(addr => new ResCustAddrObj
                    {
                        CustId = addr.CustId,
                        RefAddrId = addr.RefAddrId,
                        Address = addr.Address,
                    }).ToList()
                }).ToListAsync();
            return res;
        }

        public async Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req)
        {
            var customerData = await (from c in context.Cust
                                      join refType in context.Ref_Identity_Type on c.RefIdentityTypeId equals refType.RefIdentityTypeId into refTypeGroup
                                      from refType in refTypeGroup.DefaultIfEmpty()
                                      join addr in context.Cust_Addr on c.CustId equals addr.CustId into addrGroup
                                      where c.CustId == req.id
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
                                              RefAddrId = addr.RefAddrId,
                                              Address = addr.Address
                                          }).ToList()
                                      }).AsNoTracking().FirstOrDefaultAsync();

            return customerData;
        }
    }
}
