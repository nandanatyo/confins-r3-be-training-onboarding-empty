using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;

        public ReservationTrObService(TemplateContext _context,
            IHttpContextAccessor _iHttpContextAccessor
            ) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<Reservation> GetReservation(ReqByIdObj req)
        {
            return context.Reservation.Where(a => a.ReservationId == req.Id)
                .FirstOrDefaultAsync().Result;
        }

        public async Task<ResListReservationObj> GetAllReservation()
        {
            ResListReservationObj response = new ResListReservationObj()
            {
                ListReservation = (from a in context.Reservation
                                   select new ResReservationObj
                                   {
                                       ReservationId = a.ReservationId,
                                       ReservationIdNo = a.ReservationIdNo,
                                       GuestId = a.GuestId,
                                       RoomId = a.RoomId,
                                       CheckInDt = a.CheckInDt,
                                       TotalPrice = a.TotalPrice
                                   }).ToList()
            };

            return response;
        }

        public async Task<MasterSequence> GetMasterSequenceByCode(string masterCode)
        { 
            return context.MasterSequence.Where(a => a.MasterSeqCode == masterCode)
                .FirstOrDefaultAsync().Result;
        }
    }
}
