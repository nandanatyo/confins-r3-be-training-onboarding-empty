using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
        private TemplateContext context;
        public OfficeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }


        public async Task<ResListOfficeObj> GetOfficeMemberByParentOfficeId(ReqByIdObj req)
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
    }
}
