using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
    public class GuestTrObService :  BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;
        public GuestTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<Guest> GetGuestById(ReqByIdObj req)
        {
            Guest guest = context.Guest.Where(x => x.GuestId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;
            return guest;
        }

        public async Task<Guest> GetGuestByIdNo(ReqByIdNoObj req)
        {
            Guest guest = context.Guest.Where(x => x.IdNo == req.No).AsNoTracking().FirstOrDefaultAsync().Result;
            return guest;
        }
    }
}
