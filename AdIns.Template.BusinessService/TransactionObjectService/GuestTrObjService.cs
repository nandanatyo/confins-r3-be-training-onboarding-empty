using System;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Guest;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.Interface.TransactionObjectService;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.DTO.Request.General;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
	public class GuestTrObjService: BaseService, IGuestTrObjService
	{
        private readonly TemplateContext context;

        public GuestTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<Guest> GetGuestByGuestIdNo(ReqGuestByGuestIdNoObj request)
        {
            Guest guest = context.Guest.Where(a => a.IdNo == request.IdNo).FirstOrDefaultAsync().Result;
            return guest;
        }

        public async Task<Guest> GetGuestByGuestId(ReqByIdObj request)
        {
            Guest guest = context.Guest.Where(a => a.GuestId == request.Id).FirstOrDefaultAsync().Result;
            return guest;
        }
    }
}

