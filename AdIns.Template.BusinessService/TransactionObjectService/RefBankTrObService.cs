using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.RefBank;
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
    public class RefBankTrObService : BaseService, IRefBankTrObService
    {
        private readonly TemplateContext context;

        public RefBankTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<List<DropdownRefBankObj>> GetRefBankDropdown()
        {
            //ResListRefBankObj res = new()
            //{
            //    DropdownRefBank = await context.RefBank.Select(x => new DropdownRefBankObj
            //    {
            //        RefBankId = x.RefBankId,
            //        BankName = x.BankName
            //    }).ToListAsync()
            //};
            List<DropdownRefBankObj> res = await context.RefBank.Select(x => new DropdownRefBankObj
            {
                RefBankId = x.RefBankId,
                BankName = x.BankName
            }).ToListAsync();
            return res;
        }

        public async Task<RefBank> GetRefBankEntByRefBankId(ReqByIdObj req)
        {
            RefBank bank = await context.RefBank.Where(x => x.RefBankId == req.Id).FirstOrDefaultAsync();
            return bank;
        }
    }
}
