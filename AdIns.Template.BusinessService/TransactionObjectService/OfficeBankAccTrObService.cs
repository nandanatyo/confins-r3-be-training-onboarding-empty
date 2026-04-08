using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.OfficeBankAcc;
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
    public class OfficeBankAccTrObService : BaseService, IOfficeBankAccTrObService
    {
        private readonly TemplateContext context;
        private readonly IRefMasterTrObService obService;

        public OfficeBankAccTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor,
             IRefMasterTrObService obService) : base(ContextAncessor)
        {
            this.context = context;
            this.obService = obService;
        }

        public async Task<ResListOfficeBankAccObj> GetOfficeBankAccDropdownByAccountType(ReqByCodeObj req)
        {
            ResListOfficeBankAccObj res = new()
            {
                DropdownOfficeBankAcc  = await context.OfficeBankAcc.Where(x => x.BankAccType == req.Code)
                .Select(x => new DropdownOfficeBankAccObj
                {
                    OfficeBankId = x.OfficeBankAccId,
                    Account = $"{x.OfficeBankAccCode}-{x.OfficeBankAccNo}"
                }).ToListAsync()
            };
            return res;
        }

        public async Task<OfficeBankAcc> GetOfficeBankAccEntByOfficeBankAccId(ReqByIdObj req)
        {
            OfficeBankAcc acc = await context.OfficeBankAcc.Where(x => x.OfficeBankAccId == req.Id).FirstOrDefaultAsync();
            return acc;
        }

        public async Task<ResOfficeBankAccObj> GetOfficeBankAccObjByOfficeBankAccId(ReqByIdObj req)
        {
            OfficeBankAcc acc = await GetOfficeBankAccEntByOfficeBankAccId(new ReqByIdObj { Id = req.Id });
            RefMaster master = await obService.GetRefMasterEntByMasterType(new ReqByCodeObj { Code = acc.MrBankAccPurpose });
            if (master == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Account Purpose" });
            }
            ResOfficeBankAccObj res = new()
            {
                BankAccType = acc.BankAccType,
                MrBankAccPurpose = acc.MrBankAccPurpose,
                RefMasterId = master.RefMasterId,
                EndBalAmt = acc.EndBalAmt,
                OfficeBankAccBranch = acc.OfficeBankAccBranch,
                OfficeBankAccCode = acc.OfficeBankAccCode,
                OfficeBankAccId = acc.OfficeBankAccId,
                OfficeBankAccName = acc.OfficeBankAccName,
                OfficeBankAccNo = acc.OfficeBankAccNo,
                RefBankId = acc.RefBankId,
                RefCurrId = acc.RefCurrId,
                RefOfficeId = acc.RefOfficeId
            };
            return res;
        }
    }
}
