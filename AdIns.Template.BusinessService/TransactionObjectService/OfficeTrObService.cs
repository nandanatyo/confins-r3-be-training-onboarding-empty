using AdIns.Core.Service;
using AdIns.Template.DTO.Request;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.Common;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Response.Office;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OfficeTrObService : BaseService, IOfficeTrObService
    {
        private readonly TemplateContext context;

        public OfficeTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResListBranchOfficeObj> GetListBranchObjByOfficeCode(ReqByCodeObj req)
        {
            ResListBranchOfficeObj res = new()
            {
                ListBranchObj = await (from o1 in context.Office join o2 in context.Office
                                       on o1.OfficeId equals o2.OfficeParentId
                                       where o1.OfficeCode == req.Code
                                        select new BranchOfficeObj
                                        {
                                            OfficeCode = o2.OfficeCode,
                                            OfficeName = o2.OfficeName,
                                            OfficeAddress = o2.OfficeAddress
                                        }).ToListAsync()
            };

            return res;
        }

        public async Task<ResListMainOfficeObj> GetListMainBranchObj()
        {
            ResListMainOfficeObj res = new()
            {
                ListMainObj = await (from o1 in context.Office
                                      where o1.MainBranch == true
                                      select new MainOfficeObj
                                      {
                                          OfficeId = o1.OfficeId,
                                          OfficeName = o1.OfficeName,
                                      }).ToListAsync()
            };

            return res;
        }

        public async Task<Office> GetOfficeEntByOfficeCode(ReqByCodeObj req)
        {
            Office off = await context.Office.Where(x => x.OfficeCode == req.Code).FirstOrDefaultAsync();
            return off ?? null;
        }

        public async Task<Office> GetOfficeEntByOfficeId(ReqByIdObj req)
        {
            Office off = await context.Office.Where(x => x.OfficeId == req.Id).FirstOrDefaultAsync();
            return off ?? null;
        }

        public async Task<ResOfficeObj> GetOfficeObjByOfficeCode(ReqByCodeObj req)
        {
            ResOfficeObj res = await (from off in context.Office
                                      join e in context.Employee on off.OfficeId equals e.OfficeId into kabobs
                                      join z in context.RefZipCode on off.RefZipcodeId equals z.RefZipcodeId
                                      where off.IsActive && off.OfficeCode == req.Code 
                                      select new ResOfficeObj
                                      {
                                          Address = off.OfficeAddress,
                                          MainBranch = off.MainBranch,
                                          OfficeCode = off.OfficeCode,
                                          OfficeName = off.OfficeName,
                                          OfficeParentId = off.OfficeParentId,
                                          PhoneNumber = off.OfficePhoneNumber,
                                          ZipcodeId = off.RefZipcodeId,
                                          Kecamatan = z.Kecamatan,
                                          Kelurahan = z.Kelurahan,
                                          Kota = z.Kota,
                                          Zipcode = z.Zipcode,
                                          ListEmployeeInformationObj = kabobs.Select(x => new EmployeeInformationObj
                                          {
                                              EmployeeCode = x.EmployeeCode,
                                              EmployeeName = x.EmployeeName,
                                              Address = x.EmployeeAddress,
                                              PhoneNumber = x.EmployeePhoneNumber,
                                              ContractStatus = x.ContractStatus
                                          }).ToList()
                                      }).AsNoTracking().FirstOrDefaultAsync();
            return res;
        }
    }
}
