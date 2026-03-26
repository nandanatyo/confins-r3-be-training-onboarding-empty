using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.DTO.Res.EmployeeFamily;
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

        public OfficeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base
                (iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListEmployeeByOfficeObj> GetListEmployeeByOfficeId(ReqByIdObj req)
        {
            var employeeData = await context.Office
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
                            EmployeePhoneNumber = f.EmployeePhoneNumber
                        }).ToList()
                }).AsNoTracking().FirstOrDefaultAsync();

            return employeeData;
        }

        public async Task<ResListOfficeObj> GetAllChildOffices(ReqByIdObj req)
        {
            var childOffice = await context.Office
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
                                        select new ResOfficeObj
                                        {
                                            OfficeId = o.OfficeId,
                                            OfficeName = o.OfficeName
                                        }).ToList();
            return res;
        }


    }
    
}
