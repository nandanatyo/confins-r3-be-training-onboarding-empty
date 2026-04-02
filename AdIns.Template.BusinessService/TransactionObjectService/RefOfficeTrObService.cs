using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.RefOffice;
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
    public class RefOfficeTrObService: BaseService, IRefOfficeTrObService
    {
        private readonly TemplateContext context;

        public RefOfficeTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefOfficeObj> GetAllRefOfficeObj()
        {
            ResListRefOfficeObj res = new ResListRefOfficeObj();
            res.ListRefOffice = await (from o in context.RefOffice
                                       select new ResRefOfficeObj
                                       {
                                           OfficeName = o.OfficeName,
                                           RefOfficeId = o.RefOfficeId,
                                       }).ToListAsync();

            return res;
        }
    }
}
