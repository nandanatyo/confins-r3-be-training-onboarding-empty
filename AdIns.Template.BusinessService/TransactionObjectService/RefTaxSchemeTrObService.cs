using AdIns.Core.Service;
using AdIns.Foundation.DTO.Response.RefOffice;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Office;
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
    public class RefTaxSchemeTrObService: BaseService, IRefTaxSchemeService
    {
        private readonly TemplateContext context;
        public RefTaxSchemeTrObService(TemplateContext templateContext,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = templateContext;
        }

        public async Task<List<string>> GetContractStatus()
        {
            return await context.RefTaxSchemes
                .Select(x => x.ContractStatus)
                .Distinct()
                .ToListAsync();
        }
    }
}
