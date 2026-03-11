using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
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
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;

        public ReservationTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<Reservation> GetReservationById(ReqByIdObj request)
        {
            Reservation reservation = await context.Reservation.Where(x => x.ReservationId == request.Id).FirstOrDefaultAsync();
            return reservation ?? null;
        }

        public async Task<Reservation> GetReservationByGuestId(ReqByIdObj request)
        {
            Reservation reservation = await context.Reservation.Where(x => x.GuestId == request.Id).AsNoTracking().FirstOrDefaultAsync();
            return reservation ?? null;
        }
    }
}
