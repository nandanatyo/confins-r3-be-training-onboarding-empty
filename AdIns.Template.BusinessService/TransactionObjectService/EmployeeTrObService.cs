using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Foundation.DTO.Response.CustAddr;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.employeefamily;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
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

        public async Task<ResEmployeeObj> GetEmployeeDetailsByEmployeeId(ReqByIdObj req)
        {
            var employeeData = await(from e in context.Employee
                                     join ef in context.EmployeeFamily on e.EmployeeId equals ef.EmployeeId into empFam
                                     join z in context.RefZipcode on e.RefZipcodeId equals z.RefZipcodeId into zipGroup
                                     from z in zipGroup.DefaultIfEmpty()
                                     join o in context.Office on e.OfficeId equals o.OfficeId into officeGroup
                                     from o in officeGroup.DefaultIfEmpty()
                                     where e.EmployeeId == req.id
                                     select new ResEmployeeObj
                                     {
                                         EmployeeCode = e.EmployeeCode,
                                         EmployeeId = e.EmployeeId,
                                         EmployeeName = e.EmployeeName,
                                         EmployeePhoneNumber = e.EmployeePhoneNumber,
                                         KtpNo = e.KtpNo,
                                         IsMarried = e.IsMarried,
                                         Gender = e.Gender,
                                         JoinDt = e.JoinDt,
                                         EmployeeAddress = e.EmployeeAddress,
                                         RefZipcodeId = e.RefZipcodeId,
                                         Zipcode = z.Zipcode,
                                         Kecamatan = z.Kecamatan,
                                         Kelurahan = z.Kelurahan,
                                         Kota = z.Kota,
                                         EmployeeStatus = e.EmployeeStatus,
                                         ContractStatus = e.ContractStatus,
                                         AssignedStatus = e.AssignedStatus,
                                         OfficeName = o.OfficeName,
                                         ListEmployeeFamily = empFam.Select(family => new ResEmployeeFamily
                                         {
                                             EmployeeId = family.EmployeeId,
                                             RefFamilyRelationId = family.RefFamilyRelationId,
                                             FamilyName = family.FamilyName,
                                             FamilyAddress = family.FamilyAddress,
                                             FamilyPhoneNumber = family.FamilyPhoneNumber
                                         }).ToList()
                                     }).AsNoTracking().FirstOrDefaultAsync();

            return employeeData;
        }

        public async Task<ResListEmployeeObj> GetEmployeeByOfficeId(ReqByIdObj req)
        {
            ResListEmployeeObj res = new ResListEmployeeObj();
            res.ListEmployee = await (from e in context.Employee
                                      where e.OfficeId == req.id
                                      select new ResEmployeeObj
                                      {
                                          EmployeeId = e.EmployeeId,
                                          EmployeeName = e.EmployeeName,
                                          EmployeeAddress = e.EmployeeAddress,
                                          EmployeePhoneNumber = e.EmployeePhoneNumber,
                                          ContractStatus = e.ContractStatus
                                      }).ToListAsync();
            return res;

        }

        public async Task<EmployeeHistory> GetLastHistoryByEmployeeId(ReqByIdObj req)
        {
            EmployeeHistory lastHistory = await context.EmployeeHistory.AsNoTracking()
                .Where(x => x.EmployeeId == req.id).OrderByDescending(x => x.UpdateSeq).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return lastHistory;
        }

        public async Task SyncEmployeeTaxScheme(Employee emp)
        {
            IQueryable<EmpTaxScheme> existingTax = context.EmpTaxScheme.Where(x => x.EmployeeId == emp.EmployeeId);
            if (existingTax.Any())
            {
                context.EmpTaxScheme.RemoveRange(existingTax);
            }

           List<RefTaxScheme> refTaxSchemes = await context.RefTaxScheme
                .Where(x => x.ContractStatus == emp.ContractStatus)
                .ToListAsync();

            if (refTaxSchemes.Any())
            {
                foreach (RefTaxScheme refTax in refTaxSchemes)
                {
                    EmpTaxScheme newTax = new EmpTaxScheme()
                    {
                        EmployeeId = emp.EmployeeId,
                        EmpItemKey = refTax.ItemKey,
                        RefTaxSchemeId = refTax.RefTaxSchemeId
                    };

                    await context.EmpTaxScheme.AddAsync(newTax);
                }
            }
        }
    }
}
