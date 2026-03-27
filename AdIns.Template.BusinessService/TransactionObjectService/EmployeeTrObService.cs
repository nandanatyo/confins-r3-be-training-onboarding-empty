using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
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


        public async Task<Employee> GetEmployeeByKtpNo(ReqByCodeObj req)
        {
            Employee employee = context.Employee.Where(x => x.KtpNo == req.Code).FirstOrDefaultAsync().Result;
            return employee;
        }


        public async Task<ResEmployeeObj> GetEmployeeDetailByEmployeeId(ReqByIdObj req)
        {
            var employeeData = await (from e in context.Employee
                                      join ef in context.EmployeeFamily on e.EmployeeId equals ef.EmployeeId into empFam
                                      join z in context.RefZipcode on e.RefZipcodeId equals z.RefZipcodeId into zipGroup
                                      from z in zipGroup.DefaultIfEmpty()
                                      join o in context.Office on e.OfficeId equals o.OfficeId into officeGroup
                                      from o in officeGroup.DefaultIfEmpty()
                                      where e.EmployeeId == req.Id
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
                                          ListEmployeeFamily = empFam.Select(family => new ResEmployeeFamilyObj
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


        public async Task SyncEmployeeTaxScheme(Employee employee)
        {
            IQueryable<EmpTaxScheme> existingTax = context.EmpTaxScheme.Where(x => x.EmployeeId == employee.EmployeeId);
            if (existingTax.Any())
            {
                context.EmpTaxScheme.RemoveRange(existingTax);
            }

            List<RefTaxScheme> refTaxSchemes = await context.RefTaxScheme
                 .Where(x => x.ContractStatus == employee.ContractStatus)
                 .ToListAsync();

            if (refTaxSchemes.Any())
            {
                foreach (RefTaxScheme refTax in refTaxSchemes)
                {
                    EmpTaxScheme newTax = new EmpTaxScheme()
                    {
                        EmployeeId = employee.EmployeeId,
                        EmpItemKey = refTax.ItemKey,
                        RefTaxSchemeId = refTax.RefTaxSchemeId
                    };

                    await context.EmpTaxScheme.AddAsync(newTax);
                }
            }
        }


        public async Task<EmployeeHistory> GetLastHistoryByEmployeeId(ReqByIdObj req)
        {
            EmployeeHistory lastHistory = await context.EmployeeHistory.AsNoTracking()
                .Where(x => x.EmployeeId == req.Id).OrderByDescending(x => x.UpdateSeq).FirstOrDefaultAsync();
            return lastHistory;
        }

    }
}
