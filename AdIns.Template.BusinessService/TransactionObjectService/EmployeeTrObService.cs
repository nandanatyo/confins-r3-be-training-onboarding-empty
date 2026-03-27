using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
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
            Employee emp = await context.Employee
                .Include(x => x.EmployeeFamilies)
                .ThenInclude(f => f.RefFamilyRelations)
                .Include(x => x.RefZipcodes)
                .Include(x => x.Offices)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EmployeeId == req.Id);

            if (emp == null)
            {
                return null;
            }

            ResEmployeeObj res = new ResEmployeeObj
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

                Zipcode = emp.RefZipcodes != null ? emp.RefZipcodes.Zipcode : null,
                Kecamatan = emp.RefZipcodes != null ? emp.RefZipcodes.Kecamatan : null,
                Kelurahan = emp.RefZipcodes != null ? emp.RefZipcodes.Kelurahan : null,
                Kota = emp.RefZipcodes != null ? emp.RefZipcodes.Kota : null,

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

            return res;
        }

        public async Task<List<ResEmployeeObj>> GetAllEmployee()
        {
            List<Employee> listEmp = await context.Employee
                .Include(x => x.RefZipcodes)
                .AsNoTracking()
                .ToListAsync();

            List<ResEmployeeObj> result = listEmp.Select(emp => new ResEmployeeObj
            {
                EmployeeId = emp.EmployeeId,
                EmployeeCode = emp.EmployeeCode,
                EmployeeName = emp.EmployeeName,
                KtpNo = emp.KtpNo,
                Gender = emp.Gender,
                Address = emp.EmployeeAddress,
                PhoneNumber = emp.EmployeePhoneNumber,

                Zipcode = emp.RefZipcodes != null ? emp.RefZipcodes.Zipcode : null,
                Kecamatan = emp.RefZipcodes != null ? emp.RefZipcodes.Kecamatan : null,
                Kelurahan = emp.RefZipcodes != null ? emp.RefZipcodes.Kelurahan : null,
                Kota = emp.RefZipcodes != null ? emp.RefZipcodes.Kota : null,

                RefZipcodeId = emp.RefZipcodeId,
                OfficeId = emp.OfficeId,

                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus
            }).ToList();

            return result;
        }
    }
}