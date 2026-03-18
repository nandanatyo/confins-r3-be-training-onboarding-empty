using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.cust;
using AdIns.Template.DTO.Response.CustAddr;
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


        public async Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = new ResListCustAndCustAddrObj();
            res.ListCustAndCustAddrObj = await(from c in context.Cust 
                                               join addr in context.CustAddr 
                                               on c.CustId equals addr.CustId
                                               into addrGroup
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
                                                   CustAddrs = addrGroup.Select(addr => new ResCustAddrObj
                                                   {
                                                       CustId = addr.CustId,
                                                       RefAddrId = addr.RefAddrId,
                                                       Address = addr.Address,
                                                   }).ToList()
                                               }).ToListAsync();
            return res;
        }

        public async Task<Cust> GetCustByFullName (ReqByNameObj req)
        {
            Cust cust = context.Cust.Where (x => x.CustFullName == req.Name).FirstOrDefaultAsync().Result;
            return cust;
        }

        public async Task<Cust> GetCustByIdNo (ReqByCodeObj req)
        {
            Cust cust = context.Cust.Where(x => x.IdNo == req.Code).FirstOrDefaultAsync().Result;
            return cust;
        }

        public async Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req)

        {

            var customerData = await (from c in context.Cust

                                      join refType in context.RefIdentityType on c.RefIdentityTypeId equals refType.RefIdType into refTypeGroup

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

                                          RefIdentityTypeId = refType.RefIdType,

                                          RefIdentityTypeName = refType.IdTypeName,

                                          CustAddrs = addrGroup.Select(addr => new ResCustAddrObj

                                          {

                                              CustId = addr.CustId,

                                              RefAddrId = addr.RefAddrId,

                                              Address = addr.Address

                                          }).ToList()

                                      }).AsNoTracking().FirstOrDefaultAsync();

            return customerData;

        }



        public async Task<Cust> GetCustByCustIdNo(ReqByCodeObj req)
        {
            Cust cust = await context.Cust.Where(x => x.IdNo == req.Code).FirstOrDefaultAsync();

            return cust;
        }
    }
}
