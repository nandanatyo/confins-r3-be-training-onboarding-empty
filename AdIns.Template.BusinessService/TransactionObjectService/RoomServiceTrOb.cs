using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RoomService;
using AdIns.Template.DTO.Response.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using Google.Protobuf.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomServiceTrOb : BaseService, IRoomServiceTrObService
    {
        TemplateContext context;
        public RoomServiceTrOb(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRoomServiceObj> GetRoomServicesByReservationId(ReqByIdObj request)
        {
            var res = await context.RoomService
                .Where(rs => rs.ReservationId == request.Id)
                .AsNoTracking()
                .Select(rs => new ResRoomServiceObj
                {
                    ReservationId = rs.ReservationId,
                    ServiceId = rs.ServiceId,
                    ServiceDescr = rs.ServiceDescr,
                    ServicePrice = rs.ServicePrice,
                    ServiceDt = rs.ServiceDt
                }).ToListAsync();

            return new ResListRoomServiceObj
            {
                ListRoomService = res
            };
        }
    }
}
