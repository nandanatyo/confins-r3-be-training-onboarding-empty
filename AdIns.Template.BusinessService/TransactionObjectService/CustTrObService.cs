using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CustTrObService : BaseService, ICustTrObService
    {
        private readonly TemplateContext context;

        public CustTrObService(TemplateContext context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResCustObj> GetCustById(ReqByIdObj request)
        {
            Cust response = context.Cust.Where(a => a.CustId == request.Id).AsNoTracking().FirstOrDefaultAsync().Result;
            return new ResCustObj()
            {
                CustId = response.CustId,
                CustFullName = response.CustFullName,
                Dob = response.Dob,
                BankName = response.BankName,
                BankBranch = response.BankBranch,
                BankAccountNo = response.BankAccountNo,
                RefIdendityTypeId = response.RefIdendityTypeId,
                IdNo = response.IdNo,
                Gender = response.Gender,
                IsMarried = response.IsMarried
            };
        }

        public async Task<Cust> GetCustByFullName (ReqByNameObj request)
        {
            Cust response = context.Cust.Where(x => x.CustFullName == request.Name).FirstOrDefaultAsync().Result;
            return response;
        }
    }
}
