using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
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

        public OfficeBankAccTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<OfficeBankAcc> GetOfficeBankAccEntByOfficeBankAccId(ReqByIdObj req)
        {
            OfficeBankAcc acc = await context.OfficeBankAcc.Where(x => x.OfficeBankAccId == req.Id).FirstOrDefaultAsync();
            return acc;
        }
    }
}
