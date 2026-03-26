using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Family;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService.Employee
{
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private readonly TemplateContext context;

        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResGetEmployeeByIdObj> GetEmployeeById(long id)
        {
            var emp = await context.Employee
                .Include(x => x.Employee_RefZipcode)
                .Include(x => x.Employee_Office)
                .Include(x => x.Employee_EmployeeFamilies)
                    .ThenInclude(f => f.EmployeeFamily_RefFamilyRelation)
                .FirstOrDefaultAsync(x => x.EmployeeId == id);

            if (emp == null) throw new Exception("Employee not found");

            var res = new ResGetEmployeeByIdObj
            {
                EmployeeId = emp.EmployeeId,
                EmployeeCode = emp.EmployeeCode,
                EmployeeName = emp.EmployeeName,
                KtpNo = emp.KtpNo,
                IsMarried = emp.IsMarried,
                Gender = emp.Gender,
                JoinDt = emp.JoinDt,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                RefZipcodeId = emp.RefZipcodeId,
                Zipcode = emp.Employee_RefZipcode?.Zipcode,
                Kelurahan = emp.Employee_RefZipcode?.Kelurahan,
                Kecamatan = emp.Employee_RefZipcode?.Kecamatan,
                Kota = emp.Employee_RefZipcode?.Kota,
                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,
                // Jika belum Assigned tampilkan '-', jika sudah tampilkan nama office
                OfficePlacement = emp.AssignedStatus == "Assigned"
                    ? emp.Employee_Office?.OfficeName
                    : "-",
                ListEmployeeFamily = emp.Employee_EmployeeFamilies.Select(f => new ResEmployeeFamilyObj
                {
                    EmployeeFamilyId = f.EmployeeFamilyId,
                    FamilyName = f.FamilyName,
                    RefFamilyRelationId = f.RefFamilyRelationId,
                    FamilyRelationName = f.EmployeeFamily_RefFamilyRelation?.FamilyRelationName,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber
                }).ToList()
            };

            return res;
        }
    }
}