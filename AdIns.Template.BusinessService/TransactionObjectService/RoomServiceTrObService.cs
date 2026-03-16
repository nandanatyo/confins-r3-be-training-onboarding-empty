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
    public class RoomServiceTrObService :  BaseService, IRoomServiceTrObService
    {
        private readonly TemplateContext context;
        public RoomServiceTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<List<ResRoomServiceObj>> GetRoomServiceByReservationId(ReqByIdObj reservationId)
        {
            return await context.RoomService
                .Where(x => x.ReservationId == reservationId.id)
                .Select(r => new ResRoomServiceObj
                {
                    ServiceDescr = r.ServiceDescr,
                    ServiceDt = r.ServiceDt,
                    ServicePrice = r.ServicePrice,
                })
                .ToListAsync();
        }
    }
}
