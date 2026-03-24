using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OfficeTrObService : BaseService, IOfficeTrObService
    {
        private readonly TemplateContext context;

        public OfficeTrObService(TemplateContext context, IHttpContextAccessor accessor)
            : base(accessor)
        {
            this.context = context;
        }

        public async Task<ResOfficeObj> GetOfficeById(ReqGetByIdObj req)
        {
            var office = await context.Office
                .Include(x => x.RefZipcodes)
                .Include(x => x.Employees)
                .FirstOrDefaultAsync(x => x.OfficeId == req.Id);

            if (office == null)
                return null;

            return new ResOfficeObj
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                MainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                Zipcode = office.RefZipcodes.Zipcode,
                Kecamatan = office.RefZipcodes.Kecamatan,
                Kelurahan = office.RefZipcodes.Kelurahan,
                Kota = office.RefZipcodes.Kota,
                Employees = office.Employees.Select(e => new ResOfficeEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeAddress = e.EmployeeAddress,
                    PhoneNumber = e.EmployeePhoneNumber
                }).ToList()
            };
        }
    }
}