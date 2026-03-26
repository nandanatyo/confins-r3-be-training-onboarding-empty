using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Family;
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

        public OfficeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResGetOfficeByIdObj> GetOfficeById(long id)
        {
            var office = await context.Office
                .Include(x => x.Office_RefZipcode)
                .Include(x => x.ParentOffice)
                .Include(x => x.Office_Employees)
                .FirstOrDefaultAsync(x => x.OfficeId == id);

            if (office == null) throw new Exception("Office not found");

            return new ResGetOfficeByIdObj
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                MainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                OfficeParentName = office.ParentOffice?.OfficeName,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipcodeId = office.RefZipcodeId,
                Zipcode = office.Office_RefZipcode?.Zipcode,
                Kelurahan = office.Office_RefZipcode?.Kelurahan,
                Kecamatan = office.Office_RefZipcode?.Kecamatan,
                Kota = office.Office_RefZipcode?.Kota,
                // Nama properti diubah menjadi ListEmployees agar konsisten
                ListEmployee = office.Office_Employees
                    .Where(e => e.EmployeeStatus == "Active")
                    .Select(e => new ResOfficeEmployeeObj
                    {
                        EmployeeId = e.EmployeeId,
                        EmployeeName = e.EmployeeName,
                        EmployeeAddress = e.EmployeeAddress,
                        EmployeePhoneNumber = e.EmployeePhoneNumber
                    }).ToList()
            };
        }
        public async Task<ResListParentOfficeObj> GetAllParentOffices()
        {
            var parentList = await context.Office
                .Where(x => x.OfficeParentId == null) 
                .Select(x => new ResGetParentOfficeObj
                {
                    OfficeId = x.OfficeId,
                    OfficeCode = x.OfficeCode,
                    OfficeName = x.OfficeName,
                    OfficeAddress = x.OfficeAddress
                })
                .ToListAsync();

            return new ResListParentOfficeObj
            {
                ListParentOffices = parentList
            };
        }

        public async Task<ResListEmployeeInOfficeObj> GetAllEmployeesInOffice(ReqByIdObj request)
        {
            List<ResEmployeeInOfficeObj> employeeList = await (
                    from e in context.Employee
                    join o in context.Office on e.OfficeId equals o.OfficeId
                    where o.OfficeId == request.id
                    select new ResEmployeeInOfficeObj
                            {
                                EmployeeCode = e.EmployeeCode,
                                EmployeeName = e.EmployeeName,
                                EmployeeAddress = e.EmployeeAddress,
                                EmployeePhoneNumber = e.EmployeePhoneNumber
                            }).ToListAsync();

            return new ResListEmployeeInOfficeObj
            {
                ListEmployees = employeeList
            };
        }

        public async Task<ResListOfficeMemberObj> GetAllChildOffices(ReqByIdObj request)
        {
            List<ResOfficeMemberObj> childOffices = await (
                from child in context.Office
                join parent in context.Office on child.OfficeParentId equals parent.OfficeId
        // Perubahan: Menggunakan request.id untuk filter
        where parent.OfficeId == request.id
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
    }
}
