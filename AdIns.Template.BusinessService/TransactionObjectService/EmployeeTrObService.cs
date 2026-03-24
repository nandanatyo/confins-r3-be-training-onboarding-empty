using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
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
        private TemplateContext context;
        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        // Mengambild data employee sesuai dengan employee id yang diminta
        public async Task<Employee> GetEmployeeByEmployeeId (ReqByIdObj req)
        {
            // Membandingkan employeeid yang ada didatabase dengan yang direquest
            Employee employee = await context.Employee.Where(x => x.EmployeeId == req.id).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return employee;
        }

        // Mengambild data employee sesuai dengan employee name yang diminta
        public async Task<Employee> GetEmployeeByEmployeeName(ReqByNameObj req)
        {
            // Membandingkan employeename yang ada didatabase dengan yang direquest
            Employee employee = await context.Employee.Where(x => x.EmployeeName == req.name).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return employee;
        }

        // Mengambild data employee sesuai dengan employee code yang diminta
        public async Task<Employee> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            // Membandingkan employeename yang ada didatabase dengan yang direquest
            Employee employee = await context.Employee.Where(x => x.EmployeeCode == req.code).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return employee;
        }
    }
}
