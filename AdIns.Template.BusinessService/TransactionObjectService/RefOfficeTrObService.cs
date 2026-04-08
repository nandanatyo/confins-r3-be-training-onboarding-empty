using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.RefBank;
using AdIns.Template.DTO.Response.RefCurr;
using AdIns.Template.DTO.Response.RefMaster;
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
    public class RefOfficeTrObService : BaseService, IRefOfficeTrObService
    {
        private readonly TemplateContext context;

        public RefOfficeTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<List<DropdownRefOfficeObj>> GetRefOfficeDropdown()
        {
            //ResListRefOfficeObj res = new()
            //{
            //    DropdownRefOffice = await context.RefOffice.Select(x => new DropdownRefOfficeObj
            //    {
            //        RefOfficeId = x.RefOfficeId,
            //        OfficeName = x.OfficeName
            //    }).ToListAsync()
            //};
            List<DropdownRefOfficeObj> res = await context.RefOffice.Select(x => new DropdownRefOfficeObj
            {
                RefOfficeId = x.RefOfficeId,
                OfficeName = x.OfficeName
            }).ToListAsync();
            return res;
        }

        public async Task<RefOffice> GetRefOfficeEntByRefOfficeId(ReqByIdObj req)
        {
            RefOffice off = await context.RefOffice.Where(x => x.RefOfficeId == req.Id).FirstOrDefaultAsync();
            return off;
        }
    }
}
