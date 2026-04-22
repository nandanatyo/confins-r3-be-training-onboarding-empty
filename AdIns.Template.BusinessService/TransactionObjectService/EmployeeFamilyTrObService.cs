using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
    public class EmployeeFamilyTrObService : BaseService, IEmployeeFamilyTrObService
    {
        private readonly TemplateContext context;

        public EmployeeFamilyTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListEmployeeFamilyObj> GetEmployeeFamiliesByEmployeeCode(ReqByCodeObj req)
        {
            ResListEmployeeFamilyObj res = new()
            {
                ListEmployeeFamiliy = (from ef in context.EmployeeFamily
                                       join e in context.Employee on ef.EmployeeId equals e.EmployeeId
                                       join r in context.RefFamilyRelation on ef.RefFamilyRelationId equals r.RefFamilyRelationId
                                       where e.EmployeeCode == req.Code
                                       select new ResEmployeeFamilyObj
                                       {
                                           EmployeeFamilyId = ef.EmployeeFamilyId,
                                           EmployeeId = e.EmployeeId,
                                           RefFamilyRelationId = r.RefFamilyRelationId,
                                           FamilyName = ef.FamilyName,
                                           FamilyAddress = ef.FamilyAddress,
                                           FamilyPhoneNumber = ef.FamilyPhoneNumber,
                                       }).AsNoTracking().ToList()
            };

            return await Task.FromResult(res);
        }

        public async Task<ResListEmployeeFamilyObj> GetEmployeeFamiliesByEmployeeId(ReqByIdObj req)
        {
            ResListEmployeeFamilyObj res = new()
            {
                ListEmployeeFamiliy = (from ef in context.EmployeeFamily
                                       join e in context.Employee on ef.EmployeeId equals e.EmployeeId
                                       join r in context.RefFamilyRelation on ef.RefFamilyRelationId equals r.RefFamilyRelationId
                                       where e.EmployeeId == req.Id
                                       select new ResEmployeeFamilyObj
                                       {
                                           EmployeeFamilyId = ef.EmployeeFamilyId,
                                           EmployeeId = e.EmployeeId,
                                           RefFamilyRelationId = r.RefFamilyRelationId,
                                           FamilyName = ef.FamilyName,
                                           FamilyAddress = ef.FamilyAddress,
                                           FamilyPhoneNumber = ef.FamilyPhoneNumber,
                                       }).AsNoTracking().ToList()
            };

            return await Task.FromResult(res);
        }

        public async Task<ResEmployeeFamilyObj> GetEmployeeFamilyByEmployeeFamilyId(ReqByIdObj req)
        {
            EmployeeFamily employeeFamily = await context.EmployeeFamily.Where(x => x.EmployeeFamilyId == req.Id)
                .AsNoTracking().FirstOrDefaultAsync();

            if (employeeFamily == null)
            {
                return null;
            }

            ResEmployeeFamilyObj res = new()
            {
                EmployeeFamilyId = employeeFamily.EmployeeFamilyId,
                EmployeeId = employeeFamily.EmployeeId,
                RefFamilyRelationId = employeeFamily.RefFamilyRelationId,
                FamilyName = employeeFamily.FamilyName,
                FamilyAddress = employeeFamily.FamilyAddress,
                FamilyPhoneNumber = employeeFamily.FamilyPhoneNumber,
            };
            return res;
        }
    }
}
