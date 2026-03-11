using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class GuestTrObService : BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;

        public GuestTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<Guest> GetById(long guestId)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.GuestId == guestId);
        }

        public async Task<Guest> GetByIdNo(string idNo)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.IdNo == idNo);
        }

        public async Task<bool> HasActiveReservation(long guestId)
        {
            DateTime today = DateTime.UtcNow.Date;

            return await context.Reservation
                .AnyAsync(x =>
                    x.GuestId == guestId &&
                    x.CheckInDt.Date <= today &&
                    x.CheckOutDt.Date >= today
                );
        }

        public async Task<ResGuestObj> GetGuestByGuestId(long guestId)
        {
            return await context.Guest
                .Where(x => x.GuestId == guestId)
                .Select(x => new ResGuestObj
                {
                    GuestId = x.GuestId,
                    FullName = x.FullName,
                    Email = x.Email,
                    IdNo = x.IdNo,
                    Phone = x.Phone,
                    IsVip = x.IsVip,
                    Address = x.Address,
                    Zipcode = x.Zipcode,
                    Kecamatan = x.Kecamatan,
                    Kelurahan = x.Kelurahan,
                    City = x.City
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> HasReservation(long guestId)
        {
            return await context.Reservation
                .AnyAsync(x => x.GuestId == guestId);
        }
    }
}