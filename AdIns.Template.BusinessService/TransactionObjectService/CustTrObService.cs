using AdIns.Core.Service;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.DTO.Response.CustAddr;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CustTrObService : BaseService, ICustTrObService
    {
        private readonly TemplateContext context;
        public CustTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context= context;
        }

        public async Task<ResCustObj> GetAllCustDataByCustId(ReqByIdObj req)
        {
            try
            {
                Cust cust = await context.Cust.Where(x => x.CustId == req.Id)
                    .Include(x => x.RefIdentityTypes)
                    .Include(x => x.CustAddrs)
                    .ThenInclude(x => x.RefAddrs)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                ResCustObj res = new ResCustObj()
                {
                    CustId = cust.CustId,
                    CustFullName = cust.CustFullName,
                    Dob = cust.Dob,
                    IdNo = cust.Idno,
                    BankBranch = cust.BankBranch,
                    BankName = cust.BankName,
                    BankAccountNo = cust.BankAccountNo,
                    Gender = cust.Gender,
                    IsMarried = cust.IsMarried,
                    RefIdentityTypeName = cust.RefIdentityTypes.IdentityTypeName,
                    Address = cust.CustAddrs.FirstOrDefault().Address

                };

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = new ResListCustAndCustAddrObj();
            res.ListCustAndCustAddrObj = await (
                from c in context.Cust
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
                    IdNo = c.Idno,
                    Gender = c.Gender,
                    IsMarried = c.IsMarried,
                    RefIdentityTypeId = c.RefIdentityTypeId,
                    CustAddrs = addrGroup.Select(addr => new ResCustAddrObj
                    {
                        CustId = addr.CustId,
                        RefAddrId = addr.RefAddrId,
                        Address = addr.Address,
                        RefAddrCode = addr.RefAddrs.RefAddrCode

                    }).ToList()
                }).ToListAsync();

            return res;
        }

        public async Task<Cust> GetCustByCustFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.name)
                .FirstOrDefaultAsync().Result;

            return cust;
        }

        public async Task<Cust> GetCustByIdNo(ReqByCodeObj req)
        {
            Cust cust = context.Cust.Where(x => x.Idno == req.code)
                            .FirstOrDefaultAsync().Result;

            return cust;
        }
    }
}
