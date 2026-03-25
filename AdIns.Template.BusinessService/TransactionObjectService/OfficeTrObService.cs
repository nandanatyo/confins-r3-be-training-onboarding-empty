using AdIns.Core.Service;
using AdIns.Foundation.DTO.Response.RefOffice;
using AdIns.Template.DataAccess.Context;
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
    public class OfficeTrObService: BaseService, IOfficeTrObService
    {
        private readonly TemplateContext context;
        public OfficeTrObService(TemplateContext templateContext,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = templateContext;
        }

        public async Task<List<ResMainOfficeObj>> GetMainBranch()
        {
            return await context.Offices
                .Where(x => x.MainBranch)
                .Select(x => new ResMainOfficeObj
                {
                    OfficeId = x.OfficeId,
                    OfficeName = x.OfficeName
                })
                .ToListAsync();
        }
    }
}
