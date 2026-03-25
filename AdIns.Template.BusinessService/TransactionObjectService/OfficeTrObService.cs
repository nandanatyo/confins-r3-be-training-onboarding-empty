using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Office.AdIns.Template.DTO.Response.Office;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using AdIns.Template.DTO.Request.Generic;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OfficeTrObService : BaseService, IOfficeTrObService
    {
        private readonly TemplateContext context;

        // Pattern BaseService
        public OfficeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListOfficeObj> GetAllParentOffice()
        {
            ResListOfficeObj res = new ResListOfficeObj();

            res.ListOffice = await (from o in context.Office
                                    where o.MainBranch == true
                                    select new ResOfficeObj
                                    {
                                        OfficeId = o.OfficeId,
                                        OfficeCode = o.OfficeCode, 
                                        OfficeName = o.OfficeName,
                                        MainBranch = o.MainBranch,
                                        IsActive = o.IsActive
                                    }).ToListAsync();

            return res;
        }

        public async Task<ResListOfficeObj> GetAllBranchOfficeByParentId(ReqByIdObj req)
        {
            ResListOfficeObj res = new ResListOfficeObj();

            res.ListOffice = await (from o in context.Office
                                    where o.OfficeParentId == req.Id
                                    select new ResOfficeObj
                                    {
                                        OfficeId = o.OfficeId,
                                        OfficeCode = o.OfficeCode,
                                        OfficeName = o.OfficeName,
                                        MainBranch = o.MainBranch,
                                        IsActive = o.IsActive,
                                        OfficeAddress = o.OfficeAddress
                                    }).ToListAsync();

            return res;
        }

        public async Task<ResOfficeDetailObj> GetOfficeByCode(ReqByCodeObj req)
        {
            ResOfficeDetailObj res = await (from o in context.Office
                                            join z in context.RefZipcode 
                                            on o.RefZipcodeId equals z.RefZipcodeId

                                            // Left Join ke Office lagi buat nyari nama Parent-nya
                                            join p in context.Office 
                                            on o.OfficeParentId equals p.OfficeId into parentGroup
                                            from p in parentGroup.DefaultIfEmpty()

                                            where o.OfficeCode == req.Code
                                            select new ResOfficeDetailObj
                                            {
                                                OfficeCode = o.OfficeCode,
                                                OfficeName = o.OfficeName,
                                                MainBranch = o.MainBranch,
                                                OfficeParentId = o.OfficeParentId,
                                                OfficeParentName = p.OfficeName,
                                                Status = o.IsActive ? "Active" : "Inactive",
                                                OfficeAddress = o.OfficeAddress,
                                                OfficePhoneNumber = o.OfficePhoneNumber,

                                                Zipcode = z.Zipcode,
                                                Kecamatan = z.Kecamatan,
                                                Kelurahan = z.Kelurahan,
                                                Kota = z.Kota
                                            }).FirstOrDefaultAsync();

            // Guard clause kalau kantornya nggak ketemu
            if (res == null)
            {
                return null;
            }

            // B. Ambil List Karyawan di kantor tersebut (Query Terpisah)
            res.ListEmployee = await (from e in context.Employee
                                      join o in context.Office on e.OfficeId equals o.OfficeId
                                      where o.OfficeCode == req.Code
                                      select new ResEmployeeByOfficeIdObj
                                      {
                                          EmployeeCode = e.EmployeeCode,
                                          EmployeeName = e.EmployeeName,
                                          EmployeeAddress = e.EmployeeAddress,
                                          EmployeePhoneNumber = e.EmployeePhoneNumber
                                      }).ToListAsync();

            // C. Ambil List Cabang (Hanya jalan kalau kantor ini Main Branch)
            if (res.MainBranch == true)
            {
                res.ListChildOffice = await (from c in context.Office
                                             join p in context.Office on c.OfficeParentId equals p.OfficeId
                                             where p.OfficeCode == req.Code
                                             select new ResOfficeObj
                                             {
                                                 OfficeId = c.OfficeId,
                                                 OfficeCode = c.OfficeCode,
                                                 OfficeName = c.OfficeName,
                                                 MainBranch = c.MainBranch,
                                                 IsActive = c.IsActive
                                             }).ToListAsync();
            }
            else
            {
                // kosongin kalo officenya berupa branch
                res.ListChildOffice = new List<ResOfficeObj>();
            }

            return res;
        }
    }
}
