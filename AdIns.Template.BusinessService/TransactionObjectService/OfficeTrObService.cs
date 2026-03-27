using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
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

        public OfficeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base (iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListEmployeeByOfficeObj> GetListEmployeeByOfficeId(ReqByIdObj req)
        {
           ResListEmployeeByOfficeObj employeeData = await context.Office
                .Where(o => o.OfficeId == req.Id)
                .Select(o => new ResListEmployeeByOfficeObj
                {
                    OfficeId = o.OfficeId,
                    ListEmployeeByOfficeObj = context.Employee
                        .Where(e => e.OfficeId == o.OfficeId)
                        .Select(f => new ResEmployeeObj
                        {
                            EmployeeId = f.EmployeeId,
                            EmployeeName = f.EmployeeName,
                            EmployeeAddress = f.EmployeeAddress,
                            EmployeeCode = f.EmployeeCode,
                            EmployeePhoneNumber = f.EmployeePhoneNumber
                        }).ToList()
                }).AsNoTracking().FirstOrDefaultAsync();

            return employeeData;
        }

        public async Task<ResListOfficeObj> GetAllChildOffices(ReqByIdObj req)
        {
            ResListOfficeObj childOffice = await context.Office
                .Where(o => o.OfficeId == req.Id)
                .Select(o => new ResListOfficeObj
                {
                    OfficeParentId = o.OfficeId,
                    ListChildOfficesObj = context.Office
                        .Where(e => e.OfficeParentId == o.OfficeId)
                        .Select(f => new ResOfficeObj
                        {
                            OfficeId = f.OfficeId,
                            OfficeName = f.OfficeName,
                            OfficeAddress = f.OfficeAddress,
                            OfficeCode = f.OfficeCode
                        }).ToList()
                }).AsNoTracking().FirstOrDefaultAsync();
            return childOffice;
        }

        public async Task<ResListOfficeObj> GetAllParentOffices()
        {
            ResListOfficeObj res = new ResListOfficeObj();

            res.ListParentOfficesObj = (from o in context.Office
                                        where o.MainBranch == true
                                        select new ResOfficeObj{
                                            OfficeId = o.OfficeId,
                                            OfficeName = o.OfficeName
                                        })
                                        .ToList();

            return res;
        }


        public async Task<ResOfficeAndEmployeeObj> GetOfficeByOfficeId(ReqByIdObj req)
        {
            ResOfficeAndEmployeeObj res = new ResOfficeAndEmployeeObj();

            Office office = await context.Office
                .Include(x => x.Employees)
                .Where(x => x.OfficeId == req.Id)
                .FirstOrDefaultAsync();

            if (office == null)
            {
                //throw new Exception($"Office with Id {req.Id} not found");
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] {$"Office with Id {req.Id}" });
            }

            res.OfficeId = office.OfficeId;
            res.OfficeCode = office.OfficeCode;
            res.OfficeName = office.OfficeName;
            res.OfficeAddress = office.OfficeAddress;
            res.OfficePhoneNumber = office.OfficePhoneNumber;
            res.OfficeParentId = office.OfficeParentId;
            res.RefZipcodeId = office.RefZipcodeId;
            res.Kota = office.RefZipcodes.Kota;
            res.Zipcode = office.RefZipcodes.Zipcode;
            res.Kelurahan = office.RefZipcodes.Kelurahan;
            res.Kecamatan = office.RefZipcodes.Kecamatan;
            res.MainBranch = office.MainBranch;

            res.ListEmployeeObj = new List<ResEmployeeObj>();

            if (office.Employees != null && office.Employees.Count > 0)
            {
                foreach (Employee emp in office.Employees)
                {
                    ResEmployeeObj empObj = new ResEmployeeObj
                    {
                        EmployeeId = emp.EmployeeId,
                        EmployeeName = emp.EmployeeName,
                        EmployeeAddress = emp.EmployeeAddress,
                        EmployeePhoneNumber = emp.EmployeePhoneNumber
                    };

                    res.ListEmployeeObj.Add(empObj);
                }
            }

            return res;
        }
    }

}