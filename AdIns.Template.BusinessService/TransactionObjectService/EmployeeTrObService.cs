using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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
            IHttpContextAccessor iHttpContextAccessor) : base
                (iHttpContextAccessor)
        {
            this.context = context;
        }


        public async Task<ResEmployeeAndFamilyObj> GetEmployeeById(ReqByIdObj req)
        {
            var employeeData = await context.Employee
                .Where(e => e.EmployeeId == req.Id)
                .Select(e => new ResEmployeeAndFamilyObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    JoinDt = e.JoinDt,
                    EmployeeAddress = e.EmployeeAddress,
                    EmployeeCode = e.EmployeeCode,
                    EmployeePhoneNumber = e.EmployeePhoneNumber,
                    ContractStatus = e.ContractStatus,
                    EmployeeStatus = e.EmployeeStatus,
                    AssignedStatus = e.AssignedStatus,
                    KtpNo = e.KtpNo,
                    Gender = e.Gender,
                    IsMarried = e.IsMarried,
                    RefZipcodeId = e.RefZipcodeId,
                    Zipcode = e.RefZipcodes.Zipcode,
                    Kota = e.RefZipcodes.Kota,
                    Kecamatan = e.RefZipcodes.Kecamatan,
                    Kelurahan = e.RefZipcodes.Kelurahan,
                    OfficeName = e.Offices != null ? e.Offices.OfficeName : "-",

                    EmployeeFamilies = context.EmployeeFamily
                        .Where(f => f.EmployeeId == e.EmployeeId)
                        .Select(f => new ResEmployeeFamilyObj
                        {
                            EmployeeId = f.EmployeeId,
                            RefFamilyRelationId = f.RefFamilyRelationId,
                            FamilyName = f.FamilyName,
                            FamilyRelationName = context.RefFamilyRelation
                                .Where(r => r.RefFamilyRelationId == f.RefFamilyRelationId)
                                .Select(r => r.FamilyRelationName)
                                .FirstOrDefault(),
                            FamilyAddress = f.FamilyAdress,
                            FamilyPhoneNumber = f.FamilyPhoneNumber
                        }).ToList()
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return employeeData;
        }

    }
}