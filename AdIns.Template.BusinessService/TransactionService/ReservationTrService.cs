using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ReservationTrService : BaseService, IReservationTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IRoomServiceTrObService iRoomServiceTrObService;
        private readonly IRoomTrObService iRoomTrObService;

        public ReservationTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IReservationTrObService iReservationTrObService,
            IRoomServiceTrObService iRoomServiceTrObService,
            IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iReservationTrObService = iReservationTrObService;
            this.iRoomServiceTrObService = iRoomServiceTrObService;
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditReservation(ReqAddEditReservationObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = req.RoomId
            };
            Room currentRoom = await iRoomTrObService.GetRoomById(reqByIdObj);

            if (!(currentRoom.RoomStat.Equals(CommonConstant.ROOM_STAT_AV))){
                // throw error
            }

            ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
            {
                IdNo = req.ReservationIdNo
            };
            Reservation currentReservation = await iReservationTrObService.GetReservationByIdNo(reqByIdNoObj);
            if(currentReservation != null)
            {
                // edit
            }
            else
            {
                // add
                Reservation newReservation = new Reservation()
                {
                    ReservationIdNo = req.ReservationIdNo,
                    GuestId = req.GuestId,
                    RoomId = req.RoomId,
                    CheckInDt = req.CheckInDt,
                    CheckOutDt = req.CheckOutDt
                };

                decimal TotalPrice = 0;
                foreach(ReqRoomServiceObj roomServiceObj in req.RoomServiceList.ListRoomServices)
                {
                    ReqByIdObj reqRoomServiceByIdObj = new ReqByIdObj()
                    {
                        Id = roomServiceObj.ServiceId
                    };

                    RoomService currentRoomService = await iRoomServiceTrObService
                        .GetRoomServiceById(reqRoomServiceByIdObj);
                    if(currentRoomService != null )
                    {
                        // throw error
                    }
                    TotalPrice += roomServiceObj.ServicePrice;

                    RoomService newRoomService = new RoomService()
                    {
                        ServiceDescr = roomServiceObj.ServiceDescr,
                        ServicePrice = roomServiceObj.ServicePrice,
                        ServiceDt = roomServiceObj.ServiceDt
                    };
                }

            }


        }

        public async Task<string> GenerateReservationNo()
        {
            return "test";
        }
    }
}
