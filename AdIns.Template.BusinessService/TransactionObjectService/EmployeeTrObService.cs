using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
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
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private TemplateContext context;
        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }


        public async Task<Employee> GetEmployeeByEmployeeId (ReqByIdObj req)
        {
            Employee employee = await context.Employee.Where(x => x.EmployeeId == req.Id).FirstOrDefaultAsync();
            return employee;
        }


        public async Task<ResListEmployeeObj> GetAllEmployees()
        {
            ResListEmployeeObj res = new ResListEmployeeObj();

            res.ListEmployee = await context.Employee
                .Select(e => new ResEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    IsMarried = e.IsMarried,
                    JoinDt = e.JoinDt,
                    KtpNo = e.KtpNo,
                    Gender = e.Gender,
                    EmployeeAddress = e.EmployeeAddress,
                    RefZipcodeId = e.RefZipcodeId,
                    ContractStatus = e.ContractStatus,
                    EmployeeStatus = e.EmployeeStatus,
                    AssignedStatus = e.AssignedStatus
                })
                .ToListAsync();

            return res;
        }


        public async Task<ResListEmployeeByOfficeIdObj> GetEmployeeByOfficeId(ReqByIdObj req)
        {
            ResListEmployeeByOfficeIdObj res = new ResListEmployeeByOfficeIdObj();

            res.ListEmployee = await (from e in context.Employee
                                    where e.OfficeId == req.Id
                                    select new ResEmployeeByOfficeIdObj
                                    {
                                        EmployeeId = e.EmployeeId,
                                        EmployeeName = e.EmployeeName,
                                        EmployeeAddress = e.EmployeeAddress,
                                        EmployeePhoneNumber = e.EmployeePhoneNumber
                                    }).ToListAsync();

            return res;
        }
    }
}
