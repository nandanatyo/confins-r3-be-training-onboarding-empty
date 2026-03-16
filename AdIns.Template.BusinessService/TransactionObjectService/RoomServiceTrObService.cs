using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Response.RoomService;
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

        public RoomServiceTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResListRoomServiceObj> GetRoomServicesByReservationId(ReqByIdObj request)
        {
            List<RoomService> roomServices = await context.RoomService.Where(x => x.ReservationId == request.Id).ToListAsync();
            return new ResListRoomServiceObj
            {
                ListRoomServiceObj = roomServices.Select(x => new ResRoomServiceObj
                {
                    ServiceDescr = x.ServiceDescr,
                    ServiceDt = x.ServiceDt,
                    ServicePrice = x.ServicePrice
                }).ToList()
            };
        }
    }
}
