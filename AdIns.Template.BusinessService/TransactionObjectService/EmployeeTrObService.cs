using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private readonly TemplateContext context;

        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Employee> GetEmployeeById(long id)
        {
            return await context.Employee
                .Include(x => x.Employee_EmployeeFamilies)
                .Include(x => x.Employee_EmpTaxSchemes)
                .AsNoTracking() // Lebih cepat untuk read-only
                .FirstOrDefaultAsync(x => x.EmployeeId == id);
        }

        public async Task<Employee> GetEmployeeByKtpNo(string ktpNo)
        {
            return await context.Employee
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.KtpNo == ktpNo);
        }
    }
}
