using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Response.Employee;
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
        public EmployeeTrObService(TemplateContext templateContext,
            IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = templateContext;
        }

        public async Task<Employee> GetEmployeeEntById(ReqByIdObj request)
        {
            return await context.Employees.Where(x => x.EmployeeId == request.Id).FirstOrDefaultAsync();
        }

        public async Task<ResEmployeeObj> GetEmployeeDataById(ReqByIdObj request)
        {
            var result = await (from e in context.Employees

                                join z in context.RefZipcodes
                                on e.RefZipcodeId equals z.RefZipcodeId into zipcodeJoin
                                from z in zipcodeJoin.DefaultIfEmpty()

                                join o in context.Offices
                                on e.OfficeId equals o.OfficeId into officeJoin
                                from o in officeJoin.DefaultIfEmpty()

                                where e.EmployeeId == request.Id

                                select new ResEmployeeObj
                                {
                                    EmployeeId = e.EmployeeId,
                                    EmployeeName = e.EmployeeName,
                                    EmployeeCode = e.EmployeeCode,
                                    KtpNo = e.KtpNo,
                                    Gender = e.Gender,
                                    IsMarried = e.IsMarried,
                                    JoinDate = e.JoinDate,
                                    EmployeeAddress = e.EmployeeAddress,
                                    EmployeePhoneNumber = e.EmployeePhoneNumber,
                                    RefZipcodeId = e.RefZipcodeId,
                                    ContractStatus = e.ContractStatus,
                                    AssignedStatus = e.AssignedStatus,

                                    // zipcode
                                    Zipcode = z.Zipcode,
                                    Kecamatan = z.Kecamatan,
                                    Kelurahan = z.Kelurahan,
                                    Kota = z.Kota,

                                    // office
                                    OfficePlacement = o.OfficeName,

                                    // families
                                    Families = (from f in context.EmployeeFamilies
                                                where f.EmployeeId == e.EmployeeId
                                                select new ReqEmployeeFamilyObj
                                                {
                                                    FamilyName = f.FamilyName,
                                                    RefFamilyRelationId = f.RefFamilyRelationId,
                                                    FamilyAddress = f.FamilyAdress,
                                                    FamilyPhoneNumber = f.FamilyPhoneNumber
                                                }).ToList()
                                })
                                .FirstOrDefaultAsync();

            return result;
        }

        public async Task ValidateEditEmployee(ReqAddEditEmployeeObj request, long? employeeId)
        {
            if (request.EmployeeId == null || request.EmployeeId == 0)
            {
                var isExist = await context.Employees
                    .AnyAsync(x => x.KtpNo == request.KtpNo);

                if (isExist)
                    throw new AdInsCustomException(ExceptionConstant.DUPL_KTP);
            }
            else
            {
                var isExist = await context.Employees
                    .AnyAsync(x => x.KtpNo == request.KtpNo && (long)employeeId != request.EmployeeId);

                if (isExist)
                    throw new AdInsCustomException(ExceptionConstant.DUPL_KTP);
            }
        }
    }
}
