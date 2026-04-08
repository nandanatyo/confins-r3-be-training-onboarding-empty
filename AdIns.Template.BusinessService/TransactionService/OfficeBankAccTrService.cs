using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeBankAccTrService : BaseService, IOfficeBankAccTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOfficeBankAccTrObService officeBankAccTrObService;
        private readonly IRefOfficeTrObService refOfficeTrObService;
        private readonly IRefBankTrObService refBankTrObService;
        private readonly IRefCurrTrObService refCurrTrObService;
        private readonly IRefMasterTrObService refMasterTrObService;

        public OfficeBankAccTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IOfficeBankAccTrObService officeBankAccTrObService,
            IRefOfficeTrObService refOfficeTrObService, IRefBankTrObService refBankTrObService,
            IRefCurrTrObService refCurrTrObService, IRefMasterTrObService refMasterTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.officeBankAccTrObService = officeBankAccTrObService;
            this.refOfficeTrObService = refOfficeTrObService;
            this.refBankTrObService = refBankTrObService;
            this.refCurrTrObService = refCurrTrObService;
            this.refMasterTrObService = refMasterTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeBankAccObj> AddEditOfficeBankAcc(ReqAddEditOfficeBankAccObj req)
        {
            if(req == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_EMPTY, new[] { "Request" });
            }
            RefOffice off = await refOfficeTrObService.GetRefOfficeEntByRefOfficeId(new ReqByIdObj { Id = req.RefOfficeId });
            if (off == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Office" });
            }
            RefBank bank = await refBankTrObService.GetRefBankEntByRefBankId(new ReqByIdObj { Id = req.RefBankId });
            if(bank == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Bank" });
            }
            RefCurr curr = await refCurrTrObService.GetRefCurrEntByRefCurrId(new ReqByIdObj { Id = req.RefCurrId });
            if(curr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Currency" });
            }
            RefMaster master = await refMasterTrObService.GetRefMasterEntByMasterType(new ReqByCodeObj { Code = req.MrBankAccPurpose });
            if(master == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Account Purpose" });
            }
            OfficeBankAcc acc = new();
            if(req.OfficeBankAccId == 0)
            {
                acc = new()
                {
                    BankAccType = req.BankAccType,
                    EndBalAmt = 0,
                    MrBankAccPurpose = req.MrBankAccPurpose,
                    OfficeBankAccBranch = req.OfficeBankAccBranch,
                    OfficeBankAccCode = req.OfficeBankAccCode,
                    OfficeBankAccName = req.OfficeBankAccName,
                    OfficeBankAccNo = req.OfficeBankAccNo,
                    RefBankId = req.RefBankId,
                    RefCurrId = req.RefCurrId,
                    RefOfficeId = req.RefOfficeId
                };
            }
            else
            {
                acc = await officeBankAccTrObService.GetOfficeBankAccEntByOfficeBankAccId(new ReqByIdObj { Id = (long)req.OfficeBankAccId });
                if (acc == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Account" });
                }
                acc.RefOfficeId = req.RefOfficeId;
                acc.RefBankId = req.RefBankId;
                acc.OfficeBankAccBranch = req.OfficeBankAccBranch;
                acc.OfficeBankAccName = req.OfficeBankAccName;
                acc.OfficeBankAccNo = req.OfficeBankAccNo;
                acc.RefCurrId = req.RefCurrId;
                acc.RefBankId = req.RefBankId;
                acc.MrBankAccPurpose = req.MrBankAccPurpose;
            }
            try
            {
                if(req.OfficeBankAccId == 0) await repository.AddAsync(acc);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
            return new ResOfficeBankAccObj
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
        }
    }
}
