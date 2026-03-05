using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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

        public async Task<ResCustObj> GetAllCustDataByCustId(ReqByIdObj req)
        {
            var customer = await context.Cust
                .Include(x => x.RefIdentityTypes)
                .Include(x => x.Addresses)
                .ThenInclude(x => x.RefAddresses)
                .Where(x => x.CustId == req.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                return null;
            }

            var res = new ResCustObj()
            {
                CustId = customer.CustId,
                CustFullName = customer.CustFullName,
                Dob = customer.Dob,
                Gender = customer.Gender,
                IsMarried = customer.IsMarried,
                IdNo = customer.IdNo,
                RefIdTypeName = customer.RefIdentityTypes.IdentityTypeName,
                ListCustAddrs = customer.Addresses.Select(addr => new ResCustAddrObj()
                {
                    CustId = customer.CustId,
                    RefAddrId = addr.RefAddrId,
                    Address = addr.Address,
                    RefAddrCode = addr.RefAddresses.RefAddrCode
                }).ToList(),
                //Address = customer.Addresses.FirstOrDefault().Address,
                BankAccountNo = customer.BankAccountNo,
                BankBranch = customer.BankBranch,
                BankName = customer.BankName,
            };

            return res;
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
                    IdNo = c.IdNo,
                    Gender = c.Gender,
                    IsMarried = c.IsMarried,
                    RefIdentityTypeId = c.RefIdentityTypeId,
                    RefIdentityTypeName = c.RefIdentityTypes.IdentityTypeName,
                    CustAddrs = addrGroup.Select(addr => new ResCustAddrObj
                    {
                        CustId = addr.CustId,
                        RefAddrId = addr.RefAddrId,
                        Address = addr.Address,
                        RefAddrCode = addr.RefAddresses.RefAddrCode
                    }).ToList()
                }).ToListAsync();

            return res;
        }

        public async Task<Cust> GetCustByFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.Name)
                .FirstOrDefaultAsync().Result;

            return cust;
        }
    }
}
