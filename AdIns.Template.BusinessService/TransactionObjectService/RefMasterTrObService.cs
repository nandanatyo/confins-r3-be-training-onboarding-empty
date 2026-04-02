using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.RefMaster;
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
    public class RefMasterTrObService : BaseService, IRefMasterTrObService
    {
        private readonly TemplateContext context;

        public RefMasterTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefMasterObj> GetAllRefMasterObj()
        {
            ResListRefMasterObj res = new ResListRefMasterObj();
            res.ListMaster = await (from m in context.RefMaster
                                    select new ResRefMasterObj
                                    {
                                        MasterCode = m.MasterCode,
                                    }).ToListAsync();
            return res;
        }
    }
}
