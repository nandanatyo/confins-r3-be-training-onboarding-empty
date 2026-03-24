using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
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
    }
}
