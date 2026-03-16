using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Service;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.RoomService;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);  
        }

        public async Task<ResReservationObj> GetReservationById(ReqByIdObj req)
        {
            try
            {
                Reservation reservation = await context.Reservations
                    .AsNoTracking()
                    .Include(r => r.Reservation_RoomServices)
                    .FirstOrDefaultAsync(r => r.ReservationId == req.Id);

                if (reservation == null)
                    return null;

                return new ResReservationObj
                {
                    ReservationId = reservation.ReservationId,
                    ReservationIdNo = reservation.ReservationIdNo,
                    GuestId = reservation.GuestId,
                    RoomId = reservation.RoomId,
                    CheckInDt = reservation.CheckInDt,
                    CheckOutDt = reservation.CheckOutDt,
                    TotalPrice = reservation.TotalPrice,
                    RoomServices = reservation.Reservation_RoomServices
                        .Select(rs => new ResRoomServiceObj
                        {
                            ServiceId = rs.ServiceId,
                            ServiceDescr = rs.ServiceDescr,
                            ServicePrice = rs.ServicePrice,
                            ServiceDt = rs.ServiceDt
                        })
                        .ToList()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting reservation by id: {ex.Message}", ex);
            }
        }

        public async Task<ResListReservationObj> GetAllReservations()
        {
            try
            {
                List<ResReservationObj> reservations = await context.Reservations
                    .AsNoTracking()
                    .Include(r => r.Reservation_RoomServices)
                    .Select(r => new ResReservationObj
                    {
                        ReservationId = r.ReservationId,
                        ReservationIdNo = r.ReservationIdNo,
                        GuestId = r.GuestId,
                        RoomId = r.RoomId,
                        CheckInDt = r.CheckInDt,
                        CheckOutDt = r.CheckOutDt,
                        TotalPrice = r.TotalPrice,
                        RoomServices = r.Reservation_RoomServices
                            .Select(rs => new ResRoomServiceObj
                            {
                                ServiceId = rs.ServiceId,
                                ServiceDescr = rs.ServiceDescr,
                                ServicePrice = rs.ServicePrice,
                                ServiceDt = rs.ServiceDt
                            })
                            .ToList()
                    })
                    .ToListAsync();

                return new ResListReservationObj
                {
                    ReservationList = reservations
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all reservations: {ex.Message}", ex);
            }
        }

        public async Task<string> GenerateReservationNo()
        {
            try
            {
                string todayDate = DateTime.Now.ToString("yyMMdd");
                string reservationPrefix = "RSV";

                MasterSequence ms = await context.MasterSequences
                    .Where(s => s.MasterSeqCode == "RSV")
                    .FirstOrDefaultAsync();

                int nextSequenceNo;

                if (ms == null)
                {
                    nextSequenceNo = 1;
                    ms = new MasterSequence
                    {
                        SequenceName = reservationPrefix,
                        SeqNo = nextSequenceNo,
                        MasterSeqCode = "RSV"
                    };
                    await context.MasterSequences.AddAsync(ms);
                }
                else
                {
                    nextSequenceNo = ms.SeqNo;
                }

                string reservationNo = $"{reservationPrefix}{todayDate}{nextSequenceNo:D4}";

                ms.SeqNo = ms.SeqNo + 1;

                await repository.SaveChangesAsync();

                return reservationNo;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in GenerateReservationNo: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public decimal CalculateRoomPrice(Room room, DateTime checkInDt, DateTime checkOutDt)
        {
            int numberOfNights = (checkOutDt.Date - checkInDt.Date).Days;
            if (numberOfNights <= 0)
            {
                numberOfNights = 1;
            }

            return room.PricePerNight * numberOfNights;
        }

        public decimal CalculateServicesPrice(List<ReqRoomServiceObj> services)
        {
            if (services == null || services.Count == 0)
            {
                return 0;
            }

            return services.Sum(s => s.ServicePrice);
        }

        public void ValidateReservationRequest(ReqAddEditReservationObj request)
        {
            if (request.CheckInDt >= request.CheckOutDt)
            {
                throw new Exception("Check-in date must be before check-out date");
            }

            if (request.CheckInDt < DateTime.Now.Date)
            {
                throw new Exception("Check-in date cannot be in the past");
            }
        }

        public void ValidateServiceDates(List<ReqRoomServiceObj> services, DateTime checkInDt, DateTime checkOutDt)
        {
            if (services == null || services.Count == 0)
            {
                return;
            }

            foreach (var service in services)
            {
                if (service.ServiceDt < checkInDt || service.ServiceDt > checkOutDt)
                {
                    throw new Exception("Room service date must be between check-in and check-out dates");
                }
            }
        }
    }
}
