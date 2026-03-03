using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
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
    }
}