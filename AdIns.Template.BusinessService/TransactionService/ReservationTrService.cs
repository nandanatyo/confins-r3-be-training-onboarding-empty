using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ReservationTrService : BaseService, IReservationTrService
    {
        private readonly TemplateContext context;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRepository repository;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public ReservationTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            IReservationTrObService iReservationTrObService,
            IRoomTrObService iRoomTrObService,
            Func<BaseDbContext, IRepository> repository,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iReservationTrObService = iReservationTrObService;
            this.iRoomTrObService = iRoomTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        public async Task<ResReservationObj> AddReservation(ReqAddReservationObj request)
        {
            ReqByIdObj roomRequest = new ReqByIdObj() { Id = request.RoomId };
            var room = await iRoomTrObService.GetRoomByRoomId(roomRequest);

            if(room == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            if(room.RoomStat != "AV")
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Selected room is not available." });
            }

            if(request.ListRoomServices == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] {
                    "List Room Services or List Room Service is empty!"
                });
            }
            string generatedReservationNo = await GenerateReservationNo();
            decimal totalHarga = room.PricePerNight;

            List<ReqRoomServiceObj> listReq = request.ListRoomServices;

            Reservation newReservation = new Reservation()
            {
                ReservationIdNo = generatedReservationNo,
                GuestId = request.GuestId,
                RoomId = request.RoomId,
                CheckInDt = request.CheckInDt,
                CheckOutDt = request.CheckOutDt
            };

            foreach(ReqRoomServiceObj roomServiceObj in listReq)
            {
                if (roomServiceObj.ServiceDt <= request.CheckOutDt
                    && roomServiceObj.ServiceDt >= request.CheckInDt)
                {
                    RoomService newRoomService = new RoomService()
                    {
                        ServiceDescr = roomServiceObj.ServiceDescr,
                        ServicePrice = roomServiceObj.ServicePrice,
                        ServiceDt = roomServiceObj.ServiceDt,
                    };
                    newReservation.RoomServices.Add(newRoomService);
                    totalHarga += roomServiceObj.ServicePrice;
                } else
                {
                    throw new Exception($"Service date {roomServiceObj.ServiceDt:yyyy-MM-dd} is outside stay dates.");
                }
            }
            newReservation.TotalPrice = totalHarga;

            try
            {
                await repository.AddAsync(newReservation);
                await repository.SaveChangesAsync();
            } catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return new ResReservationObj
            {
                ReservationId = newReservation.ReservationId,
                ReservationIdNo = newReservation.ReservationIdNo,
                RoomId = newReservation.RoomId,
                GuestId = newReservation.GuestId,
                CheckInDt = newReservation.CheckInDt,
                CheckOutDt = (DateTime)(newReservation.CheckOutDt),
                TotalPrice = newReservation.TotalPrice,
                ListRoomServices = newReservation.RoomServices.Select(s => new ReqRoomServiceObj
                {
                    ServiceDescr = s.ServiceDescr,
                    ServicePrice = s.ServicePrice,
                    ServiceDt = s.ServiceDt
                }).ToList()
            };
        }

        public async Task DeleteHouseKeepingReservation(ReqByIdNoObj request)
        {
            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_DHITAN_ROUTE_KEY],
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_DHITAN_EXCHANGE_NAME],
              "queue.deletehousekeeping_dhitan",
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(request, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA,
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
        }

        public async Task DeleteReservation(ReqByIdObj request)
        {
            var existingReservation = await iReservationTrObService.GetReservationByReservationId(request);

            if(existingReservation == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                if (existingReservation.RoomServices != null && existingReservation.RoomServices.Any())
                {
                    var servicesToRemove = existingReservation.RoomServices.Cast<object>().ToList();
                    repository.RemoveRange(servicesToRemove);

                    existingReservation.RoomServices.Clear();
                }
                repository.Remove(existingReservation);
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        public async Task<ResReservationObj> EditReservation(ReqEditReservationObj request)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = request.ReservationId
            };

            var existingReservation = await iReservationTrObService.GetReservationByReservationId(reqByIdObj);

            if (existingReservation == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            var room = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj { Id = request.RoomId });

            if (room.RoomStat != "AV" && room.RoomId != existingReservation.RoomId)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Selected room is not available." });
            }

            if(existingReservation.RoomServices != null && existingReservation.RoomServices.Any())
            {
                var servicesToRemove = existingReservation.RoomServices.Cast<object>().ToList();
                repository.RemoveRange(servicesToRemove);

                existingReservation.RoomServices.Clear();
            }

            try
            {
                existingReservation.RoomId = request.RoomId;
                existingReservation.GuestId = request.GuestId;
                existingReservation.CheckInDt = request.CheckInDt;
                existingReservation.CheckOutDt = request.CheckOutDt;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            decimal totalHarga = room.PricePerNight;
            List<ReqRoomServiceObj> listReq = request.ListRoomServices;

            foreach (ReqRoomServiceObj roomServiceObj in listReq)
            {
                if (roomServiceObj.ServiceDt <= request.CheckOutDt
                    && roomServiceObj.ServiceDt >= request.CheckInDt)
                {
                    RoomService newRoomService = new RoomService()
                    {
                        ServiceDescr = roomServiceObj.ServiceDescr,
                        ServicePrice = roomServiceObj.ServicePrice,
                        ServiceDt = roomServiceObj.ServiceDt,
                    };
                    existingReservation.RoomServices.Add(newRoomService);
                    totalHarga += roomServiceObj.ServicePrice;
                }
                else
                {
                    throw new Exception($"Service date {roomServiceObj.ServiceDt:yyyy-MM-dd} is outside stay dates.");
                }
            }
            existingReservation.TotalPrice = totalHarga;

            try
            {
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
            return new ResReservationObj
            {
                ReservationId = existingReservation.ReservationId,
                ReservationIdNo = existingReservation.ReservationIdNo,
                TotalPrice = existingReservation.TotalPrice,
                ListRoomServices = existingReservation.RoomServices.Select(s => new ReqRoomServiceObj
                {
                    ServiceDescr = s.ServiceDescr,
                    ServicePrice = s.ServicePrice,
                    ServiceDt = s.ServiceDt
                }).ToList()
            };
        }

        public async Task<string> GenerateReservationNo()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = $"RSV";

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSequenceCode == prefix)
                .FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = prefix,
                    SequenceNo = nextSequenceNo,
                    MasterSequenceCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SequenceNo;
            }
            string orderNo = $"{prefix}{datePart}{nextSequenceNo:D4}";
            ms.SequenceNo++;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}
