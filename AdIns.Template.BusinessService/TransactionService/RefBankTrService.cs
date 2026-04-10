using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefBank;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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

        public RefBankTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IRefBankTrObService iRefBankTrObService, IHttpContextAccessor iHttpContextAccessor)
        : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefBankTrObService = iRefBankTrObService;
        }

        public async Task AddEditRefBank(ReqAddEditRefBankObj req)
        {
            // Check if RefIdentityType exists
            ReqByIdObj reqById = new ReqByIdObj() { id = req.RefBankId };
            RefBank refBank = await context.RefBank.Where(x => x.RefBankId == req.RefBankId).FirstOrDefaultAsync();

            if (refBank == null)
            {
                RefBank newRefBank = new RefBank()
                {
                    BankName = req.BankName,
                    BankBranch = req.BankBranch,
                };
                await repository.AddAsync(newRefBank);
            }
            else
            {
                refBank.BankName = req.BankName;
                refBank.BankBranch = req.BankBranch;
            }
            await repository.SaveChangesAsync();
        }

        public async Task DeleteRefBank(ReqByIdObj req)
        {
            RefBank refBank = iRefBankTrObService.GetRefBankByRefBankId(req).Result;
            if (refBank == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BANK_ID_NOT_FOUND, new[]
                { req.id.ToString() });
            }

            repository.Remove(refBank);
            await repository.SaveChangesAsync();
        }
    }
}
