using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) 
            :base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Reservation> GetReservationByIdNo(ReqByNumberObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.ReservationIdNo == req.number)
                .FirstOrDefaultAsync().Result;
            return reservation;
        }
        public async Task<Reservation> GetReservationByGuestId(ReqByIdObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.GuestId == req.id)
                .FirstOrDefaultAsync().Result;
            return reservation;
        }
    }
}
