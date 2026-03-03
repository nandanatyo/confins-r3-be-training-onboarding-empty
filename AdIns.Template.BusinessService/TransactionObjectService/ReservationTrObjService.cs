using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
	public class ReservationTrObjService : BaseService, IReservationTrObjService
    {
		private readonly TemplateContext context;

		public ReservationTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<Reservation> GetReservationByReservationId(ReqReservationByReservationIdObj request)
        {
            Reservation reservation = context.Reservation.Where(a => a.ReservationId == request.ReservationId).FirstOrDefaultAsync().Result;
            return reservation;
        }
    }
}

