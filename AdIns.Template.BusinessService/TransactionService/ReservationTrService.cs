using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.reservation;
using AdIns.Template.DTO.Response.reservation;
using AdIns.Template.DTO.Response.roomService;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ReservationTrService : BaseService, IReservationTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public ReservationTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration,
            Func<BaseDbContext, IRepository> repository)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        // Add
        [Decorate(typeof(TransactionHandler))]
        public async Task AddReservation(ReqAddReservationObj req)
        {
            // VALIDASI ROOM
            Room room = await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
                throw new Exception("Room tidak ditemukan");

            if (room.RoomStat != "AV")
                throw new Exception("Room tidak tersedia");

            // VALIDASI TANGGAL
            int totalDays = (req.CheckOutDt - req.CheckInDt).Days;
            /*if (totalDays < 1)
                throw new Exception("Tanggal checkout tidak valid");*/

            string today = DateTime.Now.ToString("yyMMdd");

            MasterSequence seq = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.SequenceName == "RESERVATION");

            if (seq == null)
                throw new Exception("Master Sequence tidak ditemukan");

            seq.SeqNo++;

            string runningNumber = seq.SeqNo.ToString("D4");
            string reservationNo = $"RSV{today}{runningNumber}";

            // VALIDASI ROOM SERVICE DATE
            foreach (var rs in req.RoomServices)
            {
                if (rs.ServiceDate < req.CheckInDt || rs.ServiceDate > req.CheckOutDt)
                    throw new Exception("Tanggal Room Service diluar range CheckIn dan CheckOut");
            }

            // HITUNG TOTAL ROOM PRICE
            decimal totalRoomPrice = room.PricePerNight * totalDays;

            // HITUNG TOTAL SERVICE
            decimal totalServicePrice = req.RoomServices.Sum(x => x.Price);

            decimal totalPrice = totalRoomPrice + totalServicePrice;

            // INSERT RESERVATION
            Reservation reservation = new Reservation
            {
                ReservationIdNo = reservationNo,
                GuestId = req.GuestId,
                RoomId = req.RoomId,
                CheckInDt = req.CheckInDt,
                CheckOutDt = req.CheckOutDt,
                TotalPrice = totalPrice
            };
            try { 
            
                // INSERT ROOM SERVICE
                foreach (var rs in req.RoomServices)
                {
                    RoomService service = new RoomService
                    {
                        ReservationId = reservation.ReservationId,
                        ServiceDescr = rs.ServiceDescr,
                        ServicePrice = rs.Price,
                        ServiceDt = rs.ServiceDate
                    };
                    reservation.RoomServices.Add(service);
                }

                await repository.AddAsync(reservation);
                await repository.SaveChangesAsync();
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine(e.InnerException?.Message);
            }
            
        }

        // Edit
        [Decorate(typeof(TransactionHandler))]
        public async Task EditReservation(ReqEditReservationObj req)
        {
            var reservation = await context.Reservation
                .Include(x => x.RoomServices)
                .FirstOrDefaultAsync(x => x.ReservationId == req.ReservationId);

            if (reservation == null)
                throw new Exception("Reservation tidak ditemukan");

            Room room = await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
                throw new Exception("Room tidak ditemukan");

            if (room.RoomStat != "AV")
                throw new Exception("Room tidak tersedia");

            int totalDays = (req.CheckOutDt - req.CheckInDt).Days;
            /*if (totalDays < 1)
                throw new Exception("Tanggal checkout tidak valid");*/

            reservation.GuestId = req.GuestId;
            reservation.RoomId = req.RoomId;
            reservation.CheckInDt = req.CheckInDt;
            reservation.CheckOutDt = req.CheckOutDt;

            context.RoomService.RemoveRange(reservation.RoomServices);

            foreach (var rs in req.RoomServices)
            {

                RoomService service = new RoomService
                {
                    ReservationId = reservation.ReservationId,
                    ServiceDescr = rs.ServiceDescr,
                    ServicePrice = rs.Price,
                    ServiceDt = rs.ServiceDate
                };
                /*if (rs.ServiceDate > req.CheckInDt || rs.ServiceDate < req.CheckOutDt)
                    throw new Exception("Tanggal Room Service tidak valid");*/

                await repository.AddAsync(service);
            }

            // HITUNG TOTAL
            decimal totalRoomPrice = room.PricePerNight * totalDays;
            decimal totalServicePrice = req.RoomServices.Sum(x => x.Price);

            reservation.TotalPrice = totalRoomPrice + totalServicePrice;

            await repository.SaveChangesAsync();
        }

        public async Task<ResListReservationObj> GetReservationDetailByReservationIdNo(GetByCodeObj req)
        {
            // 1. Ambil data Header (Reservation join Guest, Room, RoomType)
            var data = await (from r in context.Reservation
                              join g in context.Guest on r.GuestId equals g.GuestId
                              join rm in context.Room on r.RoomId equals rm.RoomId
                              join rt in context.RoomType on rm.RoomTypeId equals rt.RoomTypeId
                              where r.ReservationIdNo == req.code
                              select new ResListReservationObj
                              {
                                  ReservationId = r.ReservationId,
                                  ReservationIdNo = r.ReservationIdNo,
                                  CheckInDt = r.CheckInDt,
                                  CheckOutDt = r.CheckOutDt,
                                  TotalPrice = r.TotalPrice,
                                  GuestId = r.GuestId,
                                  GuestName = g.FullName,
                                  IdNo = g.IdNo,
                                  RoomId = r.RoomId,
                                  RoomNo = rm.RoomNumber,
                                  RoomTypeName = rt.RoomTypeName
                              }).FirstOrDefaultAsync();

            if (data == null) return null;

            // 2. Ambil data Detail Room Service (Sesuai Entity RoomService Anda)
            data.ListRoomServiceObj = await (from rs in context.RoomService
                                             where rs.ReservationId == data.ReservationId
                                             select new RoomServiceObj
                                             {
                                                 ServiceId = rs.ServiceId,
                                                 ReservationId = rs.ReservationId,
                                                 ServiceDescr = rs.ServiceDescr, // Menggunakan ServiceDescr
                                                 ServicePrice = rs.ServicePrice, // Menggunakan ServicePrice
                                                 ServiceDt = rs.ServiceDt        // Menggunakan ServiceDt
                                             }).ToListAsync();

            return data;
        }

        public async Task<ResListReservationObj> GetReservationDetailByReservationId(ReqByIdObj req)
        {
            // 1. Ambil data Header (Reservation join Guest, Room, RoomType)
            var data = await (from r in context.Reservation
                              join g in context.Guest on r.GuestId equals g.GuestId
                              join rm in context.Room on r.RoomId equals rm.RoomId
                              join rt in context.RoomType on rm.RoomTypeId equals rt.RoomTypeId
                              where r.ReservationId == req.id
                              select new ResListReservationObj
                              {
                                  ReservationId = r.ReservationId,
                                  ReservationIdNo = r.ReservationIdNo,
                                  CheckInDt = r.CheckInDt,
                                  CheckOutDt = r.CheckOutDt,
                                  TotalPrice = r.TotalPrice,
                                  GuestId = r.GuestId,
                                  GuestName = g.FullName,
                                  IdNo = g.IdNo,
                                  RoomId = r.RoomId,
                                  RoomNo = rm.RoomNumber,
                                  RoomTypeName = rt.RoomTypeName
                              }).FirstOrDefaultAsync();

            if (data == null) return null;

            // 2. Ambil data Detail Room Service (Sesuai Entity RoomService Anda)
            data.ListRoomServiceObj = await (from rs in context.RoomService
                                             where rs.ReservationId == data.ReservationId
                                             select new RoomServiceObj
                                             {
                                                 ServiceId = rs.ServiceId,
                                                 ReservationId = rs.ReservationId,
                                                 ServiceDescr = rs.ServiceDescr, // Menggunakan ServiceDescr
                                                 ServicePrice = rs.ServicePrice, // Menggunakan ServicePrice
                                                 ServiceDt = rs.ServiceDt        // Menggunakan ServiceDt
                                             }).ToListAsync();

            return data;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteHouseKeepingTaskViaIntegration_Nathan(GetByCodeObj req)
        {
            var payloadData = new
            {
                requestDateTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                rowVersion = "string", 
                reservationIdNo = req.code
            };

            try
            {
                await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                    iConfiguration[CommonConstant.SEND_CUST_DATA_ROUTE_KEY], "HOUSEKEEPINGTASK_HARDIAN", "queue_deletehousekeeping_nathan",
                    new IntegrationRabbitMqHandlerObj()
                    {
                        Payload = JsonConvert.SerializeObject(payloadData, Formatting.None,
                            new JsonSerializerSettings()
                            {
                                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                            }),
                        IntegrationMapCode = "HOUSEKEEPINGTASK_HARDIAN",
                        SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                        TrxNo = Guid.NewGuid().ToString() 
            });
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to send message to RabbitMQ: " + ex.Message);
            }
        }
    }
}
