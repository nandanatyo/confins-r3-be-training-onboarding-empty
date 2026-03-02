using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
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
        private readonly TemplateContext context;

        public CustTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResCustObj> GetAllCustDataByCustId(ReqByIdObj req)
        {
            var res = (from c in context.Cust
                       join a in context.CustAddr
                       on c.CustId equals a.CustId
                       where c.CustId == req.id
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
                           Address = a.Address
                       }).AsNoTracking().FirstOrDefaultAsync().Result;

            return res;
        }
        
        public async Task<Cust> GetCustByFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where (x => x.CustFullName == req.name).FirstOrDefaultAsync().Result;

            return cust;
        }
        
        public async Task<Cust> GetCustByIdNo(ReqByCodeObj req)
        {
            Cust cust = context.Cust.Where (x => x.IdNo == req.code).FirstOrDefaultAsync().Result;

            return cust;
        }
    }
}
