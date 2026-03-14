using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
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

        public async Task<ResListCustObj> GetListCustAndCustAddrData()
        {
            ResListCustObj res = new ResListCustObj();
            res.ListCusts = await (from c in context.Cust
                                   select new ResCustObj
                                   {
                                       CustId = c.CustId,
                                       CustFullName = c.CustFullName,
                                       Dob = c.Dob,
                                       Gender = c.Gender,
                                       RefIdentityTypeName = c.RefIdentityTypeId,
                                       BankName = c.BankName,
                                       BankBranch = c.BankBranch,
                                       BankAccountNo = c.BankAccountNo,
                                       IdNo = c.IdNo,
                                       IsMarried = c.IsMarried,
                                       ListCustAddrs = new ResListCustAddrObj
                                       {
                                           ListCustAddr = (from ca in context.CustAddr
                                                           where ca.CustId == c.CustId
                                                           select new ResCustAddrObj
                                                           {
                                                               CustAddrId = ca.CustAddrId,
                                                               RefAddrId = ca.RefAddrId,
                                                               CustId = ca.CustId,
                                                               Address = ca.Address
                                                           }).ToList()
                                       }
                                   }).AsNoTracking().ToListAsync();

            return res;
        }

        public async Task<Cust> GetCustByFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.name).FirstOrDefaultAsync().Result;

            return cust;
        }

        public async Task<Cust> GetCustByIdNo(ReqByCodeObj req)
        {
            Cust cust = context.Cust.Where(x => x.IdNo == req.code).FirstOrDefaultAsync().Result;

            return cust;
        }

        public async Task<Cust> GetCustById(ReqByIdObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustId == req.id).FirstOrDefaultAsync().Result;

            return cust;
        }

        public async Task<ResCustObj> GetCustAndCustAddrByIdNo(ReqByCodeObj request)
        {
            ResCustObj res = await (from c in context.Cust
                                    where c.IdNo == request.code
                                    select new ResCustObj
                                    {
                                        CustId = c.CustId,
                                        CustFullName = c.CustFullName,
                                        Dob = c.Dob,
                                        Gender = c.Gender,
                                        RefIdentityTypeName = c.RefIdentityTypeId,
                                        BankName = c.BankName,
                                        BankBranch = c.BankBranch,
                                        BankAccountNo = c.BankAccountNo,
                                        IdNo = c.IdNo,
                                        IsMarried = c.IsMarried,
                                        ListCustAddrs = new ResListCustAddrObj
                                        {
                                            ListCustAddr = (from ca in context.CustAddr
                                                            where ca.CustId == c.CustId
                                                            select new ResCustAddrObj
                                                            {
                                                                CustAddrId = ca.CustAddrId,
                                                                RefAddrId = ca.RefAddrId,
                                                                CustId = ca.CustId,
                                                                Address = ca.Address
                                                            }).ToList()
                                        }
                                    }).AsNoTracking().FirstOrDefaultAsync();

            return res;
        }

        public async Task<ResListCustAddrObj> GetListAddrByCustId(ReqByIdObj request)
        {
            ResListCustAddrObj res = new ResListCustAddrObj();
            res.ListCustAddr = await (from ca in context.CustAddr
                                      where ca.CustId == request.id
                                      select new ResCustAddrObj
                                      {
                                          CustAddrId = ca.CustAddrId,
                                          RefAddrId = ca.RefAddrId,
                                          CustId = ca.CustId,
                                          Address = ca.Address
                                      }).ToListAsync();

            return res;
        }
    }
}
