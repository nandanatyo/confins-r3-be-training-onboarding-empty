using AdIns.Core.Service;
using AdIns.Template.DTO.Request;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
using AdIns.Template.Common;
using AdIns.Exp.ExceptionCustomType;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private readonly TemplateContext context;
        private readonly IEmployeeFamilyTrObService employeeFamilyTrObService;

        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor,
            IEmployeeFamilyTrObService employeeFamilyTrObService) : base(ContextAncessor)
        {
            this.context = context;
            this.employeeFamilyTrObService = employeeFamilyTrObService;
        }

        public async Task<Employee> GetEmployeeEntByEmployeeCode(ReqByCodeObj req)
        {
            Employee emp = await context.Employee.Where(x => x.EmployeeCode == req.Code).FirstOrDefaultAsync();
            return emp ?? null;
        }

        public async Task<ResEmployeeObj> GetEmployeeObjByEmployeeCode(ReqByCodeObj req)
        {
            Employee emp = await GetEmployeeEntByEmployeeCode(req);
            if(emp == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Employee not found" });
            }
            var zipId = emp.RefZipcodeId;
            var zipcodeGroup = await (from rz in context.RefZipCode
                                      where rz.RefZipcodeId == zipId
                                      select new
                                      {
                                          ZipcodeId = rz.RefZipcodeId,
                                          Zipcode = rz.Zipcode,
                                          Kecamatan = rz.Kecamatan,
                                          Kelurahan = rz.Kelurahan,
                                          Kota = rz.Kota
                                      }).FirstOrDefaultAsync();
            List<EmployeeFamilyObj> fam = await employeeFamilyTrObService.GetListEmployeeFamilyByEmployeeId(new ReqByIdObj { Id = emp.EmployeeId});
            string officePlacement = "-";
            if (emp.AssignedStatus != "Unassigned" && emp.OfficeId != null)
            {
                officePlacement = await (from e in context.Employee
                                        join o in context.Office
                                        on e.OfficeId equals o.OfficeId
                                        where e.EmployeeId == emp.EmployeeId
                                         select o.OfficeName).AsNoTracking().FirstOrDefaultAsync();
            }
            ResEmployeeObj res = new()
            {
                EmployeeCode = emp.EmployeeCode,
                EmployeeName = emp.EmployeeName,
                Address = emp.EmployeeAddress,
                ContractStatus = emp.ContractStatus,
                IsMarried = emp.IsMarried,
                Gender = emp.Gender.ToString(),
                JoinDate = emp.JoinDt,
                ZipcodeId = zipcodeGroup.ZipcodeId,
                Zipcode = zipcodeGroup.Zipcode,
                Kecamatan = zipcodeGroup.Kecamatan,
                Kota = zipcodeGroup.Kota,
                Kelurahan = zipcodeGroup.Kelurahan,
                KtpNumber = emp.KtpNo,
                PhoneNumber = emp.EmployeePhoneNumber,
                AssignedStatus = emp.AssignedStatus,
                EmployeeStatus = emp.EmployeeStatus,
                OfficePlacement = officePlacement,
                FamilyInformationList = fam,
            };
            return res;
        }

        public async Task<Employee> GetEmployeeByEmployeeKtpNo(ReqByCodeObj req)
        {
            Employee emp = await context.Employee.Where(x => x.KtpNo == req.Code).AsNoTracking().FirstOrDefaultAsync();
            return emp ?? null;
        }

        public async Task<ResListEmployeeOfficeViewObj> GetListEmployeeObjByOfficeCode(ReqByCodeObj req)
        {
            ResListEmployeeOfficeViewObj res = new()
            {
                ListEmployeeObj = await (from em in context.Employee join o in context.Office on em.OfficeId equals o.OfficeId
                                         where em.EmployeeStatus == "Active" && em.AssignedStatus == "Assigned"
                                         && em.OfficeId != null && o.OfficeCode == req.Code
                                         select new EmployeeOfficeViewObj
                                         {
                                             EmployeeName = em.EmployeeName,
                                             Address = em.EmployeeAddress,
                                             PhoneNumber = em.EmployeePhoneNumber
                                         }).ToListAsync()
            };
                
            return res;
        }
    }
}
