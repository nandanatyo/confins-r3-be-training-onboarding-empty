using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public async Task<Employee> GetEmployeeByCode(ReqByCodeObj req)
        {
            Employee employee = context.Employee.Where(x => x.EmployeeCode == req.Code).FirstOrDefaultAsync().Result;
            return employee;
        }

        public async Task<Employee> GetEmployeeByName(ReqByNameObj req)
        {
            Employee employee = context.Employee.Where(x=> x.EmployeeName == req.Name).FirstOrDefaultAsync().Result;
            return employee;
        }
    }
}
