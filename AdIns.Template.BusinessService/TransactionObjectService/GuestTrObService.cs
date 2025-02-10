using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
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
    public class GuestTrObService : BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;

        public GuestTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<Guest> GetGuestById(ReqByIdObj request)
        {
            Guest guest = await context.Guest.Where(Q => Q.GuestId == request.Id).FirstOrDefaultAsync();
            if (guest == null)
            {
                return null;
            }
            return guest;
        }
        public async Task<Guest> GetGuestByIdNo(ReqGuestByIdNoObj request)
        {
            Guest guest = await context.Guest.Where(Q => Q.IdNo == request.IdNo).FirstOrDefaultAsync();
            if (guest == null)
            {
                return null;
            }
            return guest;
        }
    }
}
