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

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private readonly TemplateContext context;

        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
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
                return null;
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
            List<EmployeeFamilyObj> fam = await (from ef in context.EmployeeFamily join rfr in context.RefFamilyRelation
                                                 on ef.RefFamilyRelationId equals rfr.RefFamilyRelationId
                                                 where ef.EmployeeId == emp.EmployeeId
                                                 select new EmployeeFamilyObj
                                                 {
                                                     FamilyName = ef.FamilyName,
                                                     Address = ef.FamilyAddress,
                                                     PhoneNumber = ef.FamilyPhoneNumber,
                                                     FamilyRelationId = ef.RefFamilyRelationId,
                                                     FamilyRelation = rfr.FamilyRelationName
                                                 }).ToListAsync();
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
                FamilyInformationList = fam,
            };
            return res;
        }

        public async Task<Employee> GetEmployeeByEmployeeKtpNo(ReqByCodeObj req)
        {
            Employee emp = await context.Employee.Where(x => x.KtpNo == req.Code).AsNoTracking().FirstOrDefaultAsync();
            return emp;
        }
    }
}
