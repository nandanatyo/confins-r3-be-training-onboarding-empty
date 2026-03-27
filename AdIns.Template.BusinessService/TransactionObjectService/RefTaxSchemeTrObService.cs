using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.RefOffice;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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

        public async Task<List<EmpTaxScheme>> GetEmployeeTaxSchemes(long req)
        {
            return await context.EmpTaxSchemes
                .Where(x => x.EmployeeId == req)
                .ToListAsync();
        }

        public async Task<List<RefTaxScheme>> GetEmployeeTaxSchemesByContract(string contractStatus)
        {
            return await context.RefTaxSchemes
                .Where(x => x.ContractStatus == contractStatus)
                .ToListAsync();
        }
    }
}
