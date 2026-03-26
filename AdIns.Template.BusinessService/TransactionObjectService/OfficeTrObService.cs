using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.employeefamily;
using AdIns.Template.DTO.response.office;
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

        public async Task<Office> GetOfficeByOfficeId(ReqByIdObj req)
        {
            // Membandingkan officeid yang ada didatabase dengan yang direquest
            Office office = await context.Office.Where(x => x.OfficeId == req.id).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return office;
        }

        public async Task<Office> GetOfficeByOfficeCode(ReqByCodeObj req)
        {
            // Membandingkan office code yang ada didatabase dengan yang direquest
            Office office = await context.Office.Where(x => x.OfficeCode == req.code).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return office;
        }

        public async Task<ResOfficeObj> GetOfficeDetailsByOfficeId (ReqByIdObj req)
        {
            var officeData = await (from o in context.Office
                                      join e in context.Employee on o.OfficeId equals e.OfficeId into empOffice
                                      join z in context.RefZipcode on o.RefZipcodeId equals z.RefZipcodeId into zipGroup
                                      from z in zipGroup.DefaultIfEmpty()
                                      join p in context.Office on o.OfficeParentId equals p.OfficeId into parentGroup
                                      from p in parentGroup.DefaultIfEmpty()
                                      where o.OfficeId == req.id
                                      select new ResOfficeObj
                                      {
                                          OfficeId = o.OfficeId,
                                          OfficeName = o.OfficeName,
                                          OfficeCode = o.OfficeCode,
                                          MainBranch = o.MainBranch,
                                          OfficePhoneNumber = o.OfficePhoneNumber,
                                          OfficeAddress = o.OfficeAddress,
                                          OfficeParentId = o.OfficeParentId,
                                          OfficeParentName = p != null ? p.OfficeName : "-",
                                          RefZipcodeId = o.RefZipcodeId,
                                          Zipcode = z.Zipcode,
                                          Kecamatan = z.Kecamatan,
                                          Kelurahan = z.Kelurahan,
                                          Kota = z.Kota,
                                          ResListEmployee = empOffice.Select(emp => new ResEmployeeObj
                                          {
                                              EmployeeId = emp.EmployeeId,
                                              EmployeeName = emp.EmployeeName,
                                              EmployeeAddress = emp.EmployeeAddress,
                                              EmployeePhoneNumber = emp.EmployeePhoneNumber
                                          }).ToList()
                                      }).AsNoTracking().FirstOrDefaultAsync();

            return officeData;
        }

        public async Task<ResListOfficeObj> GetMemberOfficeByOfficeId(ReqByIdObj req)
        {
            ResListOfficeObj res = new ResListOfficeObj();
            res.ListOffice = await (from o in context.Office
                                      where o.OfficeParentId == req.id
                                      select new ResOfficeObj
                                      {
                                          OfficeName = o.OfficeName,
                                          OfficePhoneNumber = o.OfficePhoneNumber,
                                          OfficeAddress = o.OfficeAddress

                                      }).ToListAsync();
            return res;
        }

        public async Task<ResListOfficeObj> GetAllMainBranch()
        {
            ResListOfficeObj res = new ResListOfficeObj();

            res.ListOffice = (from o in context.Office
                              where o.MainBranch == true
                               select new ResOfficeObj
                               {
                                   OfficeId = o.OfficeId,
                                   OfficeName = o.OfficeName,
                                   OfficeCode = o.OfficeCode
                               }).ToList();
            return res;
        }
    }
}
