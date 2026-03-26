using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Office;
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
        public OfficeTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResOfficeWithEmployeeObj> GetOfficeWithEmployeeByCode(ReqByCodeObj req)
        {
            Office office = await context.Office
                   .Include(o => o.RefZipCode)
                   .Include(o => o.Employees)
                   .FirstOrDefaultAsync(o => o.OfficeCode == req.Code);

            List<ResOfficeMemberObj> officeMembers = new List<ResOfficeMemberObj>();

            if (office.MainBranch)
            {
                officeMembers = await context.Office
                    .Where(o => o.OfficeParentId == office.OfficeId)
                    .Select(o => new ResOfficeMemberObj
                    {
                        OfficeCode = o.OfficeCode,
                        OfficeName = o.OfficeName,
                        OfficeAddress = o.OfficeAddress
                    })
                    .ToListAsync();
            }

            return new ResOfficeWithEmployeeObj
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                MainBranch = office.MainBranch,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipcodeId = office.RefZipCodeId,
                Zipcode = office.RefZipCode?.ZipCode,
                Kecamatan = office.RefZipCode?.Kecamatan,
                Kelurahan = office.RefZipCode?.Kelurahan,
                Kota = office.RefZipCode?.Kota,

                Employees = office.Employees.Select(e => new ResOfficeEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeAddress = e.EmployeeAddress,
                    EmployeePhoneNumber = e.EmployeePhoneNumber
                }).ToList(),

                OfficeMembers = officeMembers
            };
        }

        public async Task<ResListOfficeMainBranchObj> GetOfficeMainBranchList()
        {
            List<ResOfficeMainBranchObj> data = await context.Office
                .Where(o => o.MainBranch && o.IsActive)
                .Select(o => new ResOfficeMainBranchObj
                {
                    OfficeId = o.OfficeId,
                    OfficeCode = o.OfficeCode,
                    OfficeName = o.OfficeName,
                    OfficeAddress = o.OfficeAddress
                })
                .ToListAsync();

            ResListOfficeMainBranchObj response = new ResListOfficeMainBranchObj
            {
                ListOfficeMainBranch = data
            };

            return response;
        }

        public async Task<Office> GetOfficeByCode(ReqByCodeObj req)
        {
            return await context.Office.FirstOrDefaultAsync(x => x.OfficeCode == req.Code);
        }
    }
}
