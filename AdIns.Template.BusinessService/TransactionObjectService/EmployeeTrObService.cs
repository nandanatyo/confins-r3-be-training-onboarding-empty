using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private readonly TemplateContext context;

        public EmployeeTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<ResEmployeeObj> GetEmployeeById(ReqGetByIdObj req)
        {
            var emp = await context.Employee
                .Include(x => x.EmployeeFamilies)
                .ThenInclude(f => f.RefFamilyRelations)
                .Include(x => x.RefZipcodes)
                .Include(x => x.Offices)
                .FirstOrDefaultAsync(x => x.EmployeeId == req.Id);

            if (emp == null)
                return null;

            return new ResEmployeeObj
            {
                EmployeeId = emp.EmployeeId,
                EmployeeCode = emp.EmployeeCode,
                EmployeeName = emp.EmployeeName,
                KtpNo = emp.KtpNo,
                Married = emp.IsMarried,
                Gender = emp.Gender,
                JoinDate = emp.JoinDate,
                Address = emp.EmployeeAddress,
                PhoneNumber = emp.EmployeePhoneNumber,

                Zipcode = emp.RefZipcodes?.Zipcode,
                Kecamatan = emp.RefZipcodes?.Kecamatan,
                Kelurahan = emp.RefZipcodes?.Kelurahan,
                Kota = emp.RefZipcodes?.Kota,

                RefZipcodeId = emp.RefZipcodeId,
                OfficeId = emp.OfficeId,

                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,

                Families = emp.EmployeeFamilies.Select(f => new ResEmployeeFamilyObj
                {
                    EmployeeFamilyId = f.EmployeeFamilyId,
                    FamilyName = f.FamilyName,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber,
                    RefFamilyRelationId = f.RefFamilyRelationId
                }).ToList()
            };
        }

        public async Task<List<ResEmployeeObj>> GetAllEmployee()
        {
            var list = await context.Employee
                .Include(x => x.RefZipcodes)
                .ToListAsync();

            return list.Select(emp => new ResEmployeeObj
            {
                EmployeeId = emp.EmployeeId,
                EmployeeCode = emp.EmployeeCode,
                EmployeeName = emp.EmployeeName,
                KtpNo = emp.KtpNo,
                Gender = emp.Gender,
                Address = emp.EmployeeAddress,
                PhoneNumber = emp.EmployeePhoneNumber,

                Zipcode = emp.RefZipcodes?.Zipcode,
                Kecamatan = emp.RefZipcodes?.Kecamatan,
                Kelurahan = emp.RefZipcodes?.Kelurahan,
                Kota = emp.RefZipcodes?.Kota,

                RefZipcodeId = emp.RefZipcodeId,
                OfficeId = emp.OfficeId,

                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus
            }).ToList();
        }
    }
}