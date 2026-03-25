using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.DTO.Res.EmployeeFamily;
using AdIns.Template.DTO.Res.Office;
using AdIns.Template.DTO.Res.RefZipCode;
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

        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Employee> GetEmployeeById(ReqByIdObj req)
        {
            Employee employee = await context.Employee
                .Include(x => x.EmployeeFamilies)
                .FirstOrDefaultAsync(x => x.EmployeeId == req.Id);
            return employee;
        }

        public async Task<ResEmployeeObj> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            ResEmployeeObj employee = await
                (from emp in context.Employee
                 join off in context.Office
                 on emp.OfficeId equals off.OfficeId into offGroup
                 from off in offGroup.DefaultIfEmpty()

                 join zip in context.RefZipCode
                 on emp.RefZipCodeId equals zip.RefZipCodeId into zipGroup
                 from zip in zipGroup.DefaultIfEmpty()

                 where emp.EmployeeCode == req.Code

                 select new ResEmployeeObj
                 {
                     EmployeeId = emp.EmployeeId,
                     EmployeeCode = emp.EmployeeCode,
                     EmployeeName = emp.EmployeeName,
                     EmployeePhoneNumber = emp.EmployeePhoneNumber,
                     KtpNo = emp.KtpNo,
                     Gender = emp.Gender,
                     IsMarried = emp.IsMarried,
                     JoinDt = emp.JoinDt,
                     EmployeeAddress = emp.EmployeeAddress,
                     EmployeeStatus = emp.EmployeeStatus,
                     ContractStatus = emp.ContractStatus,
                     AssignedStatus = emp.AssignedStatus,

                     Office = off == null ? null : new ResOfficeObj
                     {
                         OfficeId = off.OfficeId,
                         OfficeName = off.OfficeName
                     },

                     RefZipCode = zip == null ? null : new ResRefZipCodeObj
                     {
                         RefZipCodeId = zip.RefZipCodeId,
                         ZipCode = zip.ZipCode,
                         Kelurahan = zip.Kelurahan,
                         Kecamatan = zip.Kecamatan,
                         Kota = zip.Kota,
                     },

                     EmployeeFamilies = context.EmployeeFamily
                             .Where(f => f.EmployeeId == emp.EmployeeId)
                             .Select(f => new ResEmployeeFamilyObj
                             {
                                 EmployeeFamilyId = f.EmployeeFamilyId,
                                 FamilyName = f.FamilyName,
                                 RefFamilyRelationId = f.RefFamilyRelationId,
                                 EmployeeId = f.EmployeeId,
                                 FamilyAddress = f.FamilyAddress,
                                 FamilyPhoneNumber = f.FamilyPhoneNumber
                             }).ToList()
                 })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return employee;
        }
        public async Task<ResListEmployeeObj> GetAllEmployees()
        {
            ResListEmployeeObj res = new ResListEmployeeObj();

            res.ListEmployeeObj = await
                (from emp in context.Employee
                 join off in context.Office
                 on emp.OfficeId equals off.OfficeId into offGroup
                 from off in offGroup.DefaultIfEmpty()

                 join zip in context.RefZipCode
                 on emp.RefZipCodeId equals zip.RefZipCodeId into zipGroup
                 from zip in zipGroup.DefaultIfEmpty()

                 select new ResEmployeeObj
                 {
                     EmployeeId = emp.EmployeeId,
                     EmployeeCode = emp.EmployeeCode,
                     EmployeeName = emp.EmployeeName,
                     KtpNo = emp.KtpNo,
                     Gender = emp.Gender,
                     IsMarried = emp.IsMarried,
                     JoinDt = emp.JoinDt,
                     EmployeeAddress = emp.EmployeeAddress,
                     EmployeeStatus = emp.EmployeeStatus,
                     ContractStatus = emp.ContractStatus,
                     AssignedStatus = emp.AssignedStatus,

                     Office = off == null ? null : new ResOfficeObj
                     {
                         OfficeId = off.OfficeId,
                         OfficeName = off.OfficeName
                     },

                     RefZipCode = new ResRefZipCodeObj
                     {
                         RefZipCodeId = zip.RefZipCodeId,
                         ZipCode = zip.ZipCode,
                         Kelurahan = zip.Kelurahan,
                         Kecamatan = zip.Kecamatan,
                         Kota = zip.Kota,
                     }
                 })
                .AsNoTracking()
                .ToListAsync();

            return res;
        }

        public async Task<Employee> GetEmployeeByKtpNo(ReqByCodeObj req)
        {
            Employee employee = await context.Employee.FirstOrDefaultAsync(x => x.KtpNo == req.Code);
            return employee;
        }

        public async Task<Employee> GetEmployeeByCode(ReqByCodeObj req)
        {
            Employee employee = await context.Employee.FirstOrDefaultAsync(x => x.EmployeeCode == req.Code);
            return employee;
        }
    }
}
