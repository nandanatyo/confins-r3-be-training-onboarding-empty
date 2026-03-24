using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Template.DTO.Response.RefZipcode;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis.CSharp;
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
            Employee employee = context.Employee.Where(x => x.EmployeeName == req.Name).FirstOrDefaultAsync().Result;
            return employee;
        }

        public async Task<ResEmployeeObj> GetEmployeeAndEmployeFamilyByCode(ReqByCodeObj req)
        {
            ResEmployeeObj res = (from e in context.Employee
                                  join rz in context.RefZipcode
                                  on e.RefZipcodeId equals rz.RefZipcodeId

                                  join o in context.Office
                                     on e.OfficeId equals o.OfficeId into officeGroup
                                  from o in officeGroup.DefaultIfEmpty()

                                  where e.EmployeeCode == req.Code
                                  select new ResEmployeeObj
                                  {
                                      EmployeeId = e.EmployeeId,
                                      EmployeeName = e.EmployeeName,
                                      EmployeeCode = e.EmployeeCode,
                                      OfficeId = e.OfficeId,
                                      KtpNo = e.KtpNo,
                                      Gender = e.Gender,
                                      IsMarried = e.IsMarried,
                                      JoinDt = e.JoinDt.ToString("yyyy-MM-dd"),
                                      EmployeeAddress = e.EmployeeAddress,
                                      EmployeePhoneNumber = e.EmployeePhoneNumber,
                                      EmployeeStatus = e.EmployeeStatus,
                                      ContractStatus = e.ContractStatus,
                                      AssignedStatus = e.AssignedStatus,
                                      RefZipcodeId = e.RefZipcodeId,
                                      Zipcode = rz.Zipcode,
                                      Kecamatan = rz.Kecamatan,
                                      Kelurahan = rz.Kelurahan,
                                      Kota = rz.Kota,
                                      OfficePlacement = o != null ? o.OfficeName : "-",
                                      ListEmployeeFamilies = new ResListEmployeFamilyObj
                                      {
                                          ListEmployeeFamily = (from ef in context.EmployeeFamily
                                                                where ef.EmployeeId == e.EmployeeId
                                                                select new ResEmployeeFamilyObj
                                                                {
                                                                    EmployeeFamilyId = ef.EmployeeFamilyId,
                                                                    FamilyName = ef.FamilyName,
                                                                    RefFamilyRelationId = ef.RefFamilyRelationId,
                                                                    EmployeeId = ef.EmployeeId,
                                                                    FamilyAddress = ef.FamilyAddress,
                                                                    FamilyPhoneNumber = ef.FamilyPhoneNumber
                                                                }).ToList()
                                      }
                                  }).AsNoTracking().FirstOrDefaultAsync().Result;

            return res;
        }
    }
}
