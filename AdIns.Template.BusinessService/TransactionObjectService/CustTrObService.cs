using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustAddr;
using AdIns.Template.DTO.Response.Product;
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

        public async Task<Cust> GetCustByCustId(ReqByIdObj req)
        {
            Cust cust = await context.Cust.Where(x => x.CustId == req.id).FirstOrDefaultAsync();
            return cust;
        }

        public async Task<Cust> GetCustByFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where(x => x.FullName == req.name).FirstOrDefaultAsync().Result;
            return cust;
        }

        //public async Task<ResCustAllDataObj> GetCustAllDataById(ReqGetCustAllDataObj req)
        //{

        //    Cust customer = context.Cust.Where(x => x.CustId == req.CustId).AsNoTracking().FirstOrDefaultAsync().Result;
        //    RefIdentityType refIdentityType = context.RefIdentityType.Where(x => x.RefIdentityTypeId == customer.RefIdentityTypeId).AsNoTracking().FirstOrDefaultAsync().Result;
        //    List<CustAddr> custAddr = context.CustAddr.Where(x => x.CustId == customer.CustId).AsNoTracking().ToListAsync().Result;
        //    ResCustAddrObj custAddrObj = new ResCustAddrObj()
        //    {
        //        CustId = customer.CustId,
        //        RefAddrId = 
        //    };


        //    ResCustAllDataObj res = new ResCustAllDataObj();
        //    res.CustId = customer.CustId;

        //    res.FullName = customer.FullName;
        //    res.DateOfBirth = customer.DateOfBirth;
        //    res.BankName = customer.BankName;
        //    res.BankBranch  = customer.BankBranch;
        //    res.BankAccountNo = customer.BankAccountNo;
        //    res.IdNo = customer.IdNo;
        //    res.Gender = customer.Gender;
        //    res.Is_Married = customer.Is_Married;
        //    res.RefIdentityTypeName = refIdentityType.IdentityTypeName;
        //    res.Address = custAddr;

        //    return res;
        //}

        public async Task<ResListCustAndCustAddrObj> GetAllCustAndCustAddr()
        {
            ResListCustAndCustAddrObj res = new ResListCustAndCustAddrObj();

            res.ListCustAndCustAddrObj =  await (from c in context.Cust
                                             join addr in context.CustAddr
                                             on c.CustId equals addr.CustId
                                             into addrGroup
                                             //join refId in context.RefIdentityType
                                             //on c.RefIdentityTypeId equals refId
                                             //into refIdGroup
                                            select new ResCustAndCustAddrObj
                                            {
                                                CustId = c.CustId,
                                                CustFullName = c.FullName,
                                                Dob = c.DateOfBirth,
                                                RefIdentityTypeId = c.RefIdentityTypeId,
                                                BankName = c.BankName,
                                                BankBranch = c.BankBranch,
                                                BankAccountNo = c.BankAccountNo,
                                                IdNo = c.IdNo,
                                                Gender = c.Gender,
                                                IsMarried = c.Is_Married,
                                                CustAddrs = addrGroup.Select(addr => new ResCustAddrObj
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
                                      join refType in context.RefIdentityType on c.RefIdentityTypeId equals refType.RefIdentityTypeId into refTypeGroup
                                      from refType in refTypeGroup.DefaultIfEmpty()
                                      join addr in context.CustAddr on c.CustId equals addr.CustId into addrGroup
                                      where c.CustId == req.id
                                      select new ResCustAndCustAddrObj
                                      {
                                          CustId = c.CustId,
                                          CustFullName = c.FullName,
                                          Dob = c.DateOfBirth,
                                          BankName = c.BankName,
                                          BankBranch = c.BankBranch,
                                          BankAccountNo = c.BankAccountNo,
                                          IdNo = c.IdNo,
                                          Gender = c.Gender,
                                          IsMarried = c.Is_Married,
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

        public async Task<Cust> GetCustByCustIdNo(ReqByIdNoObj req)
        {
            Cust cust = await context.Cust.Where(x => x.IdNo == req.idNo).FirstOrDefaultAsync();

            return cust;
        }
    }
}