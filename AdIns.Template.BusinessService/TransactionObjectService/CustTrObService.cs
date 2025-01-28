using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustomObj;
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
            Cust cust = await context.Cust.Where(x => x.CustId == req.Id).AsNoTracking().FirstOrDefaultAsync();

            return cust;
        }

        public async Task<CustAddr> GetCustAddrByCustId(ReqByIdObj req)
        {
            CustAddr custaddr = await context.Cust_Addr.Where(x => x.CustId == req.Id).AsNoTracking().FirstOrDefaultAsync();

            return custaddr;
        }

        public async Task<Cust> GetCustByCustIdForUpdate(ReqByIdObj req)
        {
            Cust cust = await context.Cust.Where(x => x.CustId == req.Id).FirstOrDefaultAsync();

            return cust;
        }

        public async Task<Cust> GetCustByCustFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.Name).FirstOrDefaultAsync().Result;

            return cust;
        }

        public async Task<Cust> GetCustByCustIdNo(string req)
        {
            Cust cust = context.Cust.Where(x => x.IdNo == req).FirstOrDefaultAsync().Result;

            return cust;
        }

        public async Task<ResListCusObj> GetAllCustDataByRefIdentityTypeId(ReqByIdObj req)
        {
            ResListCusObj res = new ResListCusObj();
            res.ListCustObj = (from c in context.Cust
                               where c.RefIdentityTypeId == req.Id
                               select new CustObj
                               {
                                   CustId = c.CustId,
                                   CustFullName = c.CustFullName,
                                   Dob = c.Dob,
                                   IdNo = c.IdNo,
                                   Gender = c.Gender,
                                   IsMarried = c.IsMarried,
                                   RefIdentityTypeId = c.RefIdentityTypeId
                               }).ToList();
            return res;
        }

        public async Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = new ResListCustAndCustAddrObj();

            res.ListCustAndCustAddrObj = await (from c in context.Cust
                                                join addr in context.Cust_Addr on c.CustId equals addr.CustId into addrGroup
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
                                                        Address = addr.Address
                                                    }).ToList()
                                                }).ToListAsync();

            return res;
        }


    }
}
