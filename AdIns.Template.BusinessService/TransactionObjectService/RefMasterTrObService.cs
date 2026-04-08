using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.RefBank;
using AdIns.Template.DTO.Response.RefCurr;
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

        public RefMasterTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<List<DropdownRefMasterObj>> GetRefMasterDropdown()
        {
            //ResListRefMasterObj res = new()
            //{
            //    DropdownRefMaster = await context.RefMaster.Where(x => x.MasterType == "BANK_ACC_PURPOSE")
            //    .Select(x => new DropdownRefMasterObj
            //    {
            //        RefMasterId = x.RefMasterId,
            //        MasterCode = x.MasterCode,
            //    }).ToListAsync()
            //};
            List<DropdownRefMasterObj> res = await context.RefMaster.Where(x => x.MasterType == "BANK_ACC_PURPOSE")
                .Select(x => new DropdownRefMasterObj
                {
                    RefMasterId = x.RefMasterId,
                    MasterCode = x.MasterCode,
                }).ToListAsync();
            return res;
        }

        public async Task<RefMaster> GetRefMasterEntByMasterType(ReqByCodeObj req)
        {
            RefMaster master = await context.RefMaster.Where(x => x.MasterCode == req.Code).FirstOrDefaultAsync();
            return master;
        }
    }
}
