using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Guest;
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
        public GuestTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<Guest> GetGuestByGuestId(ReqByIdObj request)
        {
            Guest guest = await context.Guest
                .Where(x => x.GuestId == request.Id)
                .FirstOrDefaultAsync();

            if (guest == null)
            {
                return null;
            }

            return guest;
        }

        public async Task<ResGuestObj> GetGuestByGuestIdDisplay(ReqByIdObj request)
        {
            Guest guest = await context.Guest
                .Where(x => x.GuestId == request.Id)
                .FirstOrDefaultAsync();

            if (guest == null)
            {
                return null;
            }

            return new ResGuestObj
            {
                GuestId = guest.GuestId,
                FullName = guest.FullName,
                Email = guest.Email,
                IdNo = guest.IdNo,
                Phone = guest.Phone,
                IsVip = guest.IsVip,
                Address = guest.Address,
                ZipCode = guest.ZipCode,
                Kecamatan = guest.Kecamatan,
                Kelurahan = guest.Kelurahan,
                City = guest.City,
            };
        }

        public async Task<Guest> GetGuestByIdNo(ReqByIdNoObj request)
        {
            Guest guest = await context.Guest
                .Where(x => x.IdNo == request.IdNo)
                .FirstOrDefaultAsync();

            if (guest == null)
            {
                return null;
            }

            return guest;
        }
    }
}
