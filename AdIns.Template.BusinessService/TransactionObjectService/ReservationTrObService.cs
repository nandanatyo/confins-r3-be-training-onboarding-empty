using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.Room;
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
    public class ReservationTrObService :  BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<ResReservationObj> GetReservationById(ReqByIdObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.ReservationId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;
            ResReservationObj res = new ResReservationObj();
            res.ReservationIdNo = reservation.ReservationIdNo;
            res.GuestId = reservation.GuestId;
            res.RoomId = reservation.RoomId;
            res.CheckInDt = reservation.CheckInDt;
            res.CheckOutDt = reservation.CheckOutDt;
            res.TotalPrice = reservation.TotalPrice;

            return res;
        }
    }
}
