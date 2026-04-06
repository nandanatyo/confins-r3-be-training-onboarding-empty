using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OfficeBankAcc;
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
    public class OfficeBankAccountTrService : BaseService, IOfficeBankAccountTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private IOfficeBankAccountTrObService iOfficeBankAccountTrObService;

        public OfficeBankAccountTrService(TemplateContext context, 
            IHttpContextAccessor httpContextAccessor, 
            Func<BaseDbContext, IRepository> repository,
            IOfficeBankAccountTrObService officeBankAccountTrObService) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeBankAccountTrObService = officeBankAccountTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OfficeBankAcc> AddEditOfficeBankAcc(ReqAddEditOfficeBankAccObj request)
        {
            OfficeBankAcc officeBankAcc;
            if(request.OfficeBankAccId == null || request.OfficeBankAccId == 0)
            {
                officeBankAcc = new OfficeBankAcc()
                {
                    RefOfficeId = request.RefOfficeId,
                    RefBankId = request.RefBankId,
                    OfficeBankAccCode = request.OfficeBankAccCode,
                    OfficeBankAccBranch = request.OfficeBankAccBranch,
                    OfficeBankAccName = request.OfficeBankAccName,
                    OfficeBankAccNo = request.OfficeBankAccNo,
                    RefCurrId = request.RefCurrId,
                    BankAccType = request.BankAccType,
                    MrBankAccPurpose = request.MrBankAccPurpose,
                    EndBalAmt = 0
                };

                await repository.AddAsync(officeBankAcc);
            }
            else
            {
                ReqByIdObj req = new ReqByIdObj()
                {
                    Id = (long)request.OfficeBankAccId,
                };
                officeBankAcc = iOfficeBankAccountTrObService.GetOfficeBankAccEntById(req).Result;

                officeBankAcc.RefOfficeId = request.RefOfficeId;
                officeBankAcc.RefBankId = request.RefBankId;
                officeBankAcc.OfficeBankAccCode = request.OfficeBankAccCode;
                officeBankAcc.OfficeBankAccBranch = request.OfficeBankAccBranch;
                officeBankAcc.OfficeBankAccName = request.OfficeBankAccName;
                officeBankAcc.OfficeBankAccNo = request.OfficeBankAccNo;
                officeBankAcc.RefCurrId = request.RefCurrId;
                officeBankAcc.BankAccType = request.BankAccType;
                officeBankAcc.MrBankAccPurpose = request.MrBankAccPurpose;
            }

            try
            {
                await repository.SaveChangesAsync();
                return officeBankAcc;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
