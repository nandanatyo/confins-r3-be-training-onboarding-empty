using AdIns.Core.Service;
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
    public class OfficeTrObService: BaseService, IOfficeTrObService
    {
        private readonly TemplateContext context;
        public OfficeTrObService(TemplateContext templateContext,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = templateContext;
        }

        public async Task<Office> GetOfficeById(long id)
        {
            return await context.Offices
                .FirstOrDefaultAsync(x => x.OfficeId == id);
        }

        public async Task<List<Employee>> GetEmployeesByOfficeId(long officeId)
        {
            return await context.Employees
                .Where(x => x.OfficeId == officeId)
                .ToListAsync();
        }

        public async Task<List<Employee>> GetEmployeesByIds(List<long> ids)
        {
            return await context.Employees
                .Where(x => ids.Contains(x.EmployeeId))
                .ToListAsync();
        }

        public async Task<List<ResMainOfficeObj>> GetAllMainOffice(long? excludeId)
        {
            return await context.Offices
                .Where(x => x.IsActive &&
                            x.MainBranch &&
                            (excludeId == null || x.OfficeId != excludeId))
                .Select(x => new ResMainOfficeObj
                {
                    OfficeId = x.OfficeId,
                    OfficeName = x.OfficeName
                })
                .ToListAsync();
        }
    }
}
