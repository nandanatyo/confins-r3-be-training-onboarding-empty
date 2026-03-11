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
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;
        public ReservationTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;   
        }

        public async Task<Reservation> GetReservationByGuestId(ReqByIdObj request)
        {
            Reservation reservation = await context.Reservation
                .Where(x => x.GuestId == request.Id)
                .FirstOrDefaultAsync();

            if(reservation == null)
            {
                return null;
            }

            return reservation;
        }

        public async Task<Reservation> GetReservationByReservationId(ReqByIdObj request)
        {
            Reservation reservation = await context.Reservation
                .Where(x => x.ReservationId == request.Id)
                .FirstOrDefaultAsync();

            if (reservation == null)
            {
                return null;
            }

            return reservation;
        }

        public async Task<Reservation> GetReservationByReservationIdNo(ReqByIdNoObj request)
        {
            Reservation reservation = await context.Reservation
                .Where(x => x.ReservationIdNo == request.IdNo)
                .Include(x => x.RoomServices)
                .Include(x => x.ReservedRooms)
                .Include(x => x.Guests)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (reservation == null)
            {
                return null;
            }

            return reservation;
        }
    }
}
