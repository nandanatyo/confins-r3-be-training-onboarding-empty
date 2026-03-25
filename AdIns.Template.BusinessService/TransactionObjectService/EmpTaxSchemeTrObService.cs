using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.EmpTaxScheme;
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
    public class EmpTaxSchemeTrObService : BaseService, IEmpTaxSchemeTrObService
    {
        private readonly TemplateContext context;

        public EmpTaxSchemeTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<List<EmpTaxScheme>> GetEmpTaxSchemeByEmployeeId(ReqByIdObj req)
        {
            return await context.EmpTaxScheme
                .Where(x => x.EmployeeId == req.Id)
                .ToListAsync();
        }
    }
}
