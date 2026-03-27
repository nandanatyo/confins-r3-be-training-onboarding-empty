using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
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

        public async Task<ResListOfficeObj> GetMainBranchOffices()
        {
            List<Office> offices = await context.Office
                .Include(x => x.RefZipcodes)
                .Where(x => x.MainBranch && x.IsActive)
                .AsNoTracking()
                .ToListAsync();

            ResListOfficeObj result = new ResListOfficeObj();
            result.Offices = offices.Select(o => new ResOfficeObj
            {
                OfficeId = o.OfficeId,
                OfficeCode = o.OfficeCode,
                OfficeName = o.OfficeName,
                MainBranch = o.MainBranch,
                OfficeParentId = o.OfficeParentId,
                OfficeAddress = o.OfficeAddress,
                OfficePhoneNumber = o.OfficePhoneNumber,
                Zipcode = o.RefZipcodes != null ? o.RefZipcodes.Zipcode : null,
                Kecamatan = o.RefZipcodes != null ? o.RefZipcodes.Kecamatan : null,
                Kelurahan = o.RefZipcodes != null ? o.RefZipcodes.Kelurahan : null,
                Kota = o.RefZipcodes != null ? o.RefZipcodes.Kota : null
            }).ToList();

            return result;
        }

        public async Task<ResOfficeWithEmployeesObj> GetOfficeWithEmployeesByCode(ReqGetOfficeByCodeObj req)
        {
            Office office = await context.Office
                .Include(x => x.RefZipcodes)
                .Include(x => x.Employees)
                .Include(x => x.ChildOffices)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OfficeCode == req.OfficeCode);

            if (office == null)
            {
                return null;
            }

            ResOfficeWithEmployeesObj res = new ResOfficeWithEmployeesObj
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                MainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipcodeId = office.RefZipcodeId,

                Zipcode = office.RefZipcodes != null ? office.RefZipcodes.Zipcode : null,
                Kecamatan = office.RefZipcodes != null ? office.RefZipcodes.Kecamatan : null,
                Kelurahan = office.RefZipcodes != null ? office.RefZipcodes.Kelurahan : null,
                Kota = office.RefZipcodes != null ? office.RefZipcodes.Kota : null,

                Employees = office.Employees.Select(e => new ResOfficeEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeAddress = e.EmployeeAddress,
                    EmployeePhoneNumber = e.EmployeePhoneNumber
                }).ToList(),

                ChildOffices = office.ChildOffices.Select(c => new ResChildOfficeObj
                {
                    OfficeId = c.OfficeId,
                    OfficeCode = c.OfficeCode,
                    OfficeName = c.OfficeName,
                    OfficeAddress = c.OfficeAddress
                }).ToList()
            };

            return res;
        }

        public async Task<ResOfficeObj> GetOfficeById(ReqGetByIdObj req)
        {
            Office office = await context.Office
                .Include(x => x.RefZipcodes)
                .Include(x => x.Employees)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OfficeId == req.Id);

            if (office == null)
            {
                return null;
            }

            ResOfficeObj res = new ResOfficeObj
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                MainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,

                Zipcode = office.RefZipcodes != null ? office.RefZipcodes.Zipcode : null,
                Kecamatan = office.RefZipcodes != null ? office.RefZipcodes.Kecamatan : null,
                Kelurahan = office.RefZipcodes != null ? office.RefZipcodes.Kelurahan : null,
                Kota = office.RefZipcodes != null ? office.RefZipcodes.Kota : null,

                Employees = office.Employees.Select(e => new ResOfficeEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeAddress = e.EmployeeAddress,
                    EmployeePhoneNumber = e.EmployeePhoneNumber
                }).ToList()
            };

            return res;
        }
    }
}