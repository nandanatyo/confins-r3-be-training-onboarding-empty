using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
    public class OfficeBankAccountTrObService : BaseService, IOfficeBankAccountTrObService
    {
        private readonly TemplateContext context;

        public OfficeBankAccountTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<OfficeBankAcc> GetOfficeBankAccEntById(ReqByIdObj reqByIdObj)
        {
            return await context.OfficeBankAcc.Where(x => x.OfficeBankAccId == reqByIdObj.Id).FirstOrDefaultAsync();
        }

        public async Task<ResEditOfficeBankAccObj> GetEditOfficeBankAccObjById(ReqByIdObj reqByIdObj)
        {
            ResEditOfficeBankAccObj resEditOfficeBankAccObj = new ResEditOfficeBankAccObj();
            resEditOfficeBankAccObj = await context.OfficeBankAcc
                                                .Where(x => x.OfficeBankAccId == reqByIdObj.Id)
                                                .Select(x => new ResEditOfficeBankAccObj
                                                {
                                                    OfficeBankAccId = x.OfficeBankAccId,

                                                    RefOfficeId = x.RefOfficeId,
                                                    RefOfficeName = x.RefOffices.OfficeName,

                                                    RefBankId = x.RefBankId,
                                                    RefBankName = x.RefBanks.BankName,

                                                    RefCurrId = x.RefCurrId,
                                                    RefCurrName = x.RefCurrs.CurrName,

                                                    OfficeBankAccCode = x.OfficeBankAccCode,
                                                    OfficeBankAccBranch = x.OfficeBankAccBranch,
                                                    OfficeBankAccName = x.OfficeBankAccName,
                                                    OfficeBankAccNo = x.OfficeBankAccNo,

                                                    BankAccType = x.BankAccType,
                                                    MrBankAccPurpose = x.MrBankAccPurpose
                                                })
                                                .FirstOrDefaultAsync();
            return resEditOfficeBankAccObj;
        }

        public async Task<ResListOfficeBankAccountTypeObj> GetAllOfficeBankAccountType()
        {
            ResListOfficeBankAccountTypeObj res = new ResListOfficeBankAccountTypeObj();
            res.ListOfficeBankAccountType = await (from o in context.OfficeBankAcc
                                                   select new ResOfficeBankAccountTypeObj
                                                   {
                                                       OfficeBankAccId = o.OfficeBankAccId,
                                                       OfficeBankAccName = o.OfficeBankAccName,
                                                       BankAccType = o.BankAccType,
                                                   }).ToListAsync();
            return res;
        }
    }
}
