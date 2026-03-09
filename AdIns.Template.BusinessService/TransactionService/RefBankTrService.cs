using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefBank;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RefBankTrService : BaseService, IRefBankTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefBankTrObService iRefBankTrObService;

        public RefBankTrService(TemplateContext context, Func<BaseDbContext,IRepository> repository,IRefBankTrObService iRefBankTrObService, IHttpContextAccessor iHttpContextAcessor) : base(iHttpContextAcessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefBankTrObService = iRefBankTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRefBank(ReqAddEditRefBankObj req)
        {
            RefBank refBank = await context.RefBank.Where(x => x.RefBankId == req.RefBankId).FirstOrDefaultAsync();
            if(refBank == null)
            {
                //insert Refbank
                RefBank bank = new RefBank()
                {
                    RefBankId = req.RefBankId,
                    BankName = req.BankName,
                    BankBranch = req.BankBranch
                };
                await repository.AddAsync(bank);
            }
            else
            {
                //edit RefBank
                refBank.BankName = req.BankName;
                refBank.BankBranch = req.BankBranch;   
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefBank(ReqByNameObj req)
        {
            RefBank refBank = iRefBankTrObService.GetRefBankByRefBankName(req).Result;
            if(refBank == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REFBANK_NAME_NOT_FOUND);

            }
            repository.Remove(refBank);
            await repository.SaveChangesAsync();
        }

    }
}
