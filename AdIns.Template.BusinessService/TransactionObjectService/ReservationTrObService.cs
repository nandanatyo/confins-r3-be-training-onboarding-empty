using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.Reservation;
using AdIns.Template.DTO.Responses.RoomService;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Reservation> GetReservationByIdNo(ReqByIdNoObj req)
        {
            Reservation reservation = await context.Reservation.Where(x => x.ReservationIdNo == req.IdNo)
                .FirstOrDefaultAsync();
            return reservation;
        }

        public async Task<ResReservationObj> GetReservationByReservationId(ReqByIdObj req)
        {
            Reservation reservation = await context.Reservation.Where(x => x.ReservationId == req.Id)
                .FirstOrDefaultAsync();
            Guest guest = await context.Guest.Where(x => x.GuestId == reservation.GuestId).FirstOrDefaultAsync();
            Room room = await context.Room.Where(x => x.RoomId == reservation.RoomId).FirstOrDefaultAsync();
            ResReservationObj response = new ResReservationObj
            {
                ReservationId = reservation.ReservationId,
                ReservationNo = reservation.ReservationIdNo,
                GuestId = reservation.GuestId,
                RoomId = reservation.RoomId,
                CheckInDt = reservation.CheckInDt,
                CheckOutDt = reservation.CheckOutDt,
                TotalPrice = reservation.TotalPrice,
                GuestName = guest.FullName,
                RoomNumber = room.RoomNumber
            };
            return response;
        }
    }
}
