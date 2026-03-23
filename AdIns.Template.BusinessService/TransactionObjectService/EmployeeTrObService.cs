using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class EmployeeTrObService : BaseService, IEmployeeTrObService
    {
        private readonly TemplateContext context;
        public EmployeeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListEmployeeByOfficeIdObj> GetAllEmployeeByOfficeId(ReqByIdObj req)
        {
            ResListEmployeeByOfficeIdObj res = new ResListEmployeeByOfficeIdObj();

            res.ListEmployee = await (from e in context.Employee.AsNoTracking()
                                      where e.OfficeId == req.Id
                                      select new ResEmployeeByOfficeIdObj
                                      {
                                          EmployeeCode = e.EmployeeCode,
                                          EmployeeName = e.EmployeeName,
                                          EmployeeAddress = e.EmployeeAddress,
                                          EmployeePhoneNumber = e.EmployeePhoneNumber
                                      }).ToListAsync();

            return res;
        }

        public async Task<ResEmployeeDetailObj> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            ResEmployeeDetailObj res = await (from e in context.Employee.AsNoTracking()
                                              join z in context.RefZipcode.AsNoTracking() 
                                              on e.RefZipcodeId equals z.RefZipcodeId
                                              join o in context.Office.AsNoTracking() 
                                              on e.OfficeId equals o.OfficeId into officeGroup
                                              from o in officeGroup.DefaultIfEmpty()
                                              where e.EmployeeCode == req.Code
                                              select new ResEmployeeDetailObj
                                              {
                                                  EmployeeCode = e.EmployeeCode,
                                                  EmployeeName = e.EmployeeName,
                                                  KtpNo = e.KtpNo,
                                                  Gender = e.Gender == "M" ? "Male" : (e.Gender == "F" ? "Female" : e.Gender),
                                                  IsMarried = e.IsMarried,
                                                  JoinDt = e.JoinDt,
                                                  EmployeePhoneNumber = e.EmployeePhoneNumber,
                                                  EmployeeAddress = e.EmployeeAddress,

                                                  Zipcode = z.Zipcode,
                                                  Kecamatan = z.Kecamatan,
                                                  Kelurahan = z.Kelurahan,
                                                  Kota = z.Kota,

                                                  EmployeeStatus = e.EmployeeStatus,
                                                  ContractStatus = e.ContractStatus,
                                                  AssignedStatus = e.AssignedStatus,

                                                  OfficeName = o != null ? o.OfficeName : "-"
                                              }).FirstOrDefaultAsync();

            // Guard clause: Kalau employee nggak ketemu, langsung return null aja biar nggak error pas eksekusi list
            if (res == null)
            {
                return null;
            }

            res.ListFamily = await (from f in context.EmployeeFamily.AsNoTracking()
                                    join r in context.RefFamilyRelation.AsNoTracking() on f.RefFamilyRelationId equals r.RefFamilyRelationId
                                    join e in context.Employee.AsNoTracking() on f.EmployeeId equals e.EmployeeId
                                    where e.EmployeeCode == req.Code
                                    select new ResEmployeeFamilyObj
                                    {
                                        EmployeeFamilyId = f.EmployeeFamilyId,
                                        FamilyName = f.FamilyName,
                                        FamilyRelationName = r.FamilyRelationName,
                                        FamilyAddress = f.FamilyAddress,
                                        FamilyPhoneNumber = f.FamilyPhoneNumber
                                    }).ToListAsync();

            return res;
        }
    }
}
