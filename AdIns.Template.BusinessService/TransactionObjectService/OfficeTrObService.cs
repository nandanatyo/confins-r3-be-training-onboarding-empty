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
    }
}
