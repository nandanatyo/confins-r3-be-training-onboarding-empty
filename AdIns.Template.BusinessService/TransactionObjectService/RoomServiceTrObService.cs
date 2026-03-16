using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.reservation;
using AdIns.Template.DTO.Response.Reservation;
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
    public class RoomServiceTrObService : BaseService, IRoomServiceTrObService
    {
        private readonly TemplateContext context;
        public RoomServiceTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRoomServiceObj> GetRoomServiceByReservationId(ReqByIdObj req)
        {
            ResListRoomServiceObj res = new ResListRoomServiceObj();
            res.ListRoomServiceObj = await (from rs in context.RoomService
                                          where rs.ReservationId == req.id
                                          select new ResRoomServiceObj
                                          {
                                               RoomServiceId = rs.ServiceId,
                                               ServiceDescr = rs.ServiceDescr,
                                               ServiceDt = rs.ServiceDt,
                                               ServicePrice = rs.ServicePrice
                                          }).ToListAsync();
            return res;

        }
    }
}
