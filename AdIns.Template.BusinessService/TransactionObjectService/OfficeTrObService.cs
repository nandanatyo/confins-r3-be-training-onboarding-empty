using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Office;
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
    public class OfficeTrObService : BaseService, IOfficeTrObService
    {
        private readonly TemplateContext context;
        public OfficeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<bool> CheckOfficeNameExists(ReqByNameObj request)
        {
            return await context.Office.AsNoTracking()
                .AnyAsync(o => o.OfficeName.ToLower() == request.Name.ToLower());
        }

        public async Task<ResListOfficeMemberObj> GetAllChildOffices(ReqByCodeObj request)
        {
            List<ResOfficeMemberObj> childOffices = await (
                from child in context.Office
                join parent in context.Office on child.OfficeParentId equals parent.OfficeId
                where parent.OfficeCode == request.Code
                select new ResOfficeMemberObj
                {
                    OfficeCode = child.OfficeCode,
                    OfficeName = child.OfficeName,
                    OfficeAddress = child.OfficeAddress
                }).ToListAsync();

            ResListOfficeMemberObj response = new()
            {
                ListChildOffice = childOffices
            };

            return response;
        }

        public async Task<ResListOfficeParentObj> GetAllParentOffices()
        {
            List<ResOfficeParentObj> parentOffices = await context.Office.AsNoTracking()
                    .Where(o => o.MainBranch == true)
                    .Select(o => new ResOfficeParentObj
                    {
                        ParentOfficeId = o.OfficeId,
                        ParentOfficeName = o.OfficeName
                    }).ToListAsync();

            return new ResListOfficeParentObj
            {
                ListParentOffice = parentOffices
            };
        }

        public async Task<Office> GetOfficeByOfficeCode(ReqByCodeObj request)
        {
            return await context.Office
                .Where(o => o.OfficeCode == request.Code)
                .FirstOrDefaultAsync();
        }

        public async Task<ResOfficeAndEmployeeDetailsObj> GetOfficeByOfficeCodeDisplay(ReqByCodeObj request)
        {
            var office = await context.Office.AsNoTracking()
                .Include(o => o.RefZipCode)
                .Include(o => o.Employees)
                .Where(o => o.OfficeCode == request.Code)
                .FirstOrDefaultAsync();
            if (office == null)
            {
                return null;
            }

            return new ResOfficeAndEmployeeDetailsObj
            {
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                IsMainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipCodeId = office.RefZipCode.RefZipCodeId,
                ZipCode = office.RefZipCode?.ZipCode,
                Kecamatan = office.RefZipCode?.Kecamatan,
                Kelurahan = office.RefZipCode?.Kelurahan,
                Kota = office.RefZipCode?.Kota,
                Employees = office.Employees.Select(e => new ResEmployeeInOfficeObj
                {
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = e.EmployeeName,
                    EmployeeAddress = e.EmployeeAddress,
                    EmployeePhoneNumber = e.EmployeePhoneNumber,
                }).ToList()
            };
        }
    }
}
