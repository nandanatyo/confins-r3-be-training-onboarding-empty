using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Cust;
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
        private TemplateContext context;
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
                Address = customer.Addresses.FirstOrDefault().Address,
                BankAccountNo = customer.BankAccountNo,
                BankBranch = customer.BankBranch,
                BankName = customer.BankName,
            };

            return res;
        }
    }
}
