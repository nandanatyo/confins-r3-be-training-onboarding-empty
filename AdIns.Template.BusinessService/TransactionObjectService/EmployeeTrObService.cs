using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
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
        public EmployeeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<List<ResEmployeeObj>> GetAllEmployees()
        {
            var employees = await context.Employee
                .Include(e => e.RefZipCode)
                .Include(e => e.EmployeeFamilies)
                .Select(e => new ResEmployeeObj
                {
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.EmployeeName,
                    KtpNo = e.KtpNo,
                    IsMarried = e.IsMarried,
                    Gender = e.Gender,
                    JoinDt = e.JoinDt,
                    EmployeeAddress = e.EmployeeAddress,
                    EmployeePhoneNumber = e.EmployeePhoneNumber,
                    ContractStatus = e.ContractStatus,
                    RefZipCodeId = e.RefZipCodeId,
                    ZipCode = e.RefZipCode.ZipCode,
                    Kecamatan = e.RefZipCode.Kecamatan,
                    Kelurahan = e.RefZipCode.Kelurahan,
                    Kota = e.RefZipCode.Kota,
                    Families = e.EmployeeFamilies.Select(f => new ResEmployeeFamilyObj
                    {
                        FamilyName = f.FamilyName,
                        RefFamilyRelationId = f.RefFamilyRelationId,
                        FamilyAddress = f.FamilyAddress,
                        FamilyPhoneNumber = f.FamilyPhoneNumber,
                    }).ToList()
                }).ToListAsync();

            return employees;
        }

        public async Task<ResListEmployeeInOfficeObj> GetAllEmployeesInOffice(ReqByCodeObj request)
        {
            List<ResEmployeeInOfficeObj> employeeList = await (
                    from e in context.Employee
                    join o in context.Office on e.OfficeId equals o.OfficeId
                    where o.OfficeCode == request.Code
                    select new ResEmployeeInOfficeObj
                    {
                        EmployeeCode = e.EmployeeCode,
                        EmployeeName = e.EmployeeName,
                        EmployeeAddress = e.EmployeeAddress,
                        EmployeePhoneNumber = e.EmployeePhoneNumber
                    }).ToListAsync();

            ResListEmployeeInOfficeObj response = new()
            {
                ListEmployees = employeeList
            };

            return response;
        }

        public async Task<List<Employee>> GetCurrentEmployeesByOfficeId(ReqByIdObj request)
        {
            return await context.Employee
                .Where(e => e.OfficeId == request.Id)
                .ToListAsync();
        }

        public async Task<Employee> GetEmployeeByEmployeeCode(ReqByCodeObj request)
        {
            Employee employee = await context.Employee
                .Where(e => e.EmployeeCode == request.Code)
                .FirstOrDefaultAsync();

            return employee;
        }

        public async Task<ResEmployeeObj> GetEmployeeByEmployeeCodeDisplay(ReqByCodeObj request)
        {
            var employee = await context.Employee
                .Include(e => e.RefZipCode)
                .Include(e => e.EmployeeFamilies)
                .Include(e => e.Office)
                .Where(e => e.EmployeeCode == request.Code)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if(employee == null)
            {
                return null;
            }

            return new ResEmployeeObj
            {
                EmployeeCode = employee.EmployeeCode,
                EmployeeName = employee.EmployeeName,
                KtpNo = employee.KtpNo,
                IsMarried = employee.IsMarried,
                Gender = employee.Gender,
                JoinDt = employee.JoinDt,
                EmployeeAddress = employee.EmployeeAddress,
                EmployeePhoneNumber = employee.EmployeePhoneNumber,
                ContractStatus = employee.ContractStatus,
                RefZipCodeId = employee.RefZipCodeId,
                ZipCode = employee.RefZipCode.ZipCode,
                Kecamatan = employee.RefZipCode.Kecamatan,
                Kelurahan = employee.RefZipCode.Kelurahan,
                Kota = employee.RefZipCode.Kota,
                EmployeeStatus = employee.EmployeeStatus,
                AssignedStatus = employee.AssignedStatus,
                OfficePlacement = employee.Office?.OfficeName,
                Families = employee.EmployeeFamilies.Select(f => new ResEmployeeFamilyObj
                {
                    FamilyName = f.FamilyName,
                    RefFamilyRelationId = f.RefFamilyRelationId,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber,
                }).ToList()
            };
        }

        public async Task<Employee> GetEmployeeByKtpNo(ReqByKtpNoObj request)
        {
            Employee employee = await context.Employee
                .Where(e => e.KtpNo == request.KtpNo)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return employee;
        }

        public async Task<List<Employee>> GetEmployeesByListOfCodes(ReqByListOfCodesObj request)
        {
            return await context.Employee
                .Where(e => request.Codes.Contains(e.EmployeeCode))
                .ToListAsync();
        }

        public async Task<List<EmployeeFamily>> GetFamiliesByEmployeeId(ReqByIdObj request)
        {
            return await context.EmployeeFamily
                .Where(x => x.EmployeeId == request.Id)
                .ToListAsync();
        }

        public async Task<int> GetMaxHistorySequenceByCode(ReqByCodeObj request)
        {
            return await context.EmployeeHistory
                .Where(x => x.EmployeeCode == request.Code)
                .MaxAsync(x => x.UpdateSeq);
        }

        public async Task<List<EmpTaxScheme>> GetTaxSchemesByEmployeeId(ReqByIdObj request)
        {
            return await context.EmpTaxScheme
                .Where(x => x.EmployeeId == request.Id)
                .ToListAsync();
        }
    }
}
