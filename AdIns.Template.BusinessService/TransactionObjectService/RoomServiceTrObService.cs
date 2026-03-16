using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.VendorGrpMbr;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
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
    public class RoomServiceTrObService :BaseService, IRoomServiceTrObService
    {
        private readonly TemplateContext context;

        public RoomServiceTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResListRoomServiceObj> GetRoomServiceByResId(ReqByNoObj req)
        {
            ResListRoomServiceObj res = new ResListRoomServiceObj();
            res.ListRoomServiceByReservationIdObj =  (from rs in context.RoomServices
                                                      join rv in context.Reservations on rs.ReservationId equals rv.ReservationId
                                                        where rv.ReservationIdNo == req.No
                                                        select new ResAllRoomServicesObj
                                                        {
                                                            ServiceId = rs.ServiceId,
                                                            ReservationId = rs.ReservationId,
                                                            ServiceDesc = rs.ServiceDescr,
                                                            ServicePrice = rs.ServicePrice,
                                                            ServiceDt = rs.ServiceDt
                                                        }).ToList();
            return res;
        }
    }
}
