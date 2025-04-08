using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Generic;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.CustAddr;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Request.RoomType;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;
        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddNewRoom(ReqAddRoomObj request)
        {

            if (request.RoomStat.ToUpper() != CommonConstant.ROOM_AVAILABLE && request.RoomStat.ToUpper() != CommonConstant.ROOM_NOT_AVAILABLE)
            {
                string[] err = { "Room Status" };
                throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);

            }

            if (request.MaxCapacity > CommonConstant.ROOM_MAX_CAPACITY || request.MaxCapacity == 0)
            {
                string[] err = { "Max Capacity", CommonConstant.ROOM_MAX_CAPACITY.ToString() };
                throw new AdInsCustomException(ExceptionConstant.NOT_IN_RANGE);
            }

            Room roomNoExist = await context.Room.Where(Q => Q.RoomNumber == request.RoomNumber).AsNoTracking().FirstOrDefaultAsync();
            if (roomNoExist != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
            }

            Room newRoom = new Room
            {
                RoomNumber = request.RoomNumber,
                RoomTypeId = request.RoomTypeId,
                PricePerNight = request.PricePerNight,
                RoomStat = request.RoomStat,
                MaxCapacity = request.MaxCapacity,
            };

            if (request.ConnectedRoomId != 0)
            {
                Room roomExist = await context.Room.Where(Q => Q.RoomId == request.ConnectedRoomId).FirstOrDefaultAsync();
                if (roomExist == null)
                {
                    string[] err = { request.ConnectedRoomId.ToString() };
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
                }

                Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
                if (parentRoom != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
                }

                newRoom.ParentRoom = roomExist;
                roomExist.ParentRoom = newRoom;
            }

            await repository.AddAsync(newRoom);
            await repository.SaveChangesAsync();

            //if (hasNewData)
            //{
            //    KeyValueObj keyValueObj = new KeyValueObj
            //    {
            //        Key = CommonConstantX.KEY_CODE_TC,
            //        Value = stgMasterTCObj
            //    };

            //    await iIntegrationService.SendToRabbitMqFanoutForTrxLogging(QueueConstantX.QUEUE_KEY_INTEGRATION_MASTER_R1,
            //        iConfiguration[QueueConstantX.INTEGRATION_MASTER_R1_EXCHANGE_NAME],
            //        new IntegrationRabbitMqHandlerObj
            //        {
            //            Payload = JsonConvert.SerializeObject(keyValueObj, Formatting.None,
            //                new JsonSerializerSettings
            //                {
            //                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            //                }),
            //            IntegrationMapCode = "reftc_intmaster.ipe",
            //            SystemFrom = "FOU",
            //            TrxNo = ListStgMasterTCObj[0].MasterTCID
            //        });
            //}

        }

        public async Task CheckOutRoom(ReqByReservationIdObj request)
        {
            List<Room> roomList = new List<Room>();

            Reservation reservation = await context.Reservation
                .Where(Q => Q.ReservationId == request.ReservationId)
                .FirstOrDefaultAsync();

            if (reservation == null)
            {
                string[] err = { "Reservation" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            Room room = await context.Room
                .Where(Q => Q.RoomId == reservation.RoomId)
                .FirstOrDefaultAsync();

            if (room == null)
            {
                string[] err = { "Room " + reservation.RoomId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            roomList.Add(room);

            if (room.ConnectedRoomId != null)
            {
                Room connectedRoom = await context.Room
                    .Where(Q => Q.RoomId == room.ConnectedRoomId)
                    .FirstOrDefaultAsync();

                if (connectedRoom != null)
                {
                    roomList.Add(connectedRoom);
                }
            }

            roomList.ForEach(Q => Q.RoomStat = CommonConstant.ROOM_AVAILABLE);

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqByIdObj request)
        {
            Room isExist = await iRoomTrObService.GetRoomByRoomId(request);

            if (isExist == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Room with ID " + request.Id + " not found." });
            }

            bool hasReservations = await context.Reservation
                .AnyAsync(r => r.RoomId == request.Id);

            if (hasReservations)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_IN_USE, new[] { "Room is linked to active reservations." });
            }

            repository.Remove(isExist);
            await repository.SaveChangesAsync();
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoomAndRoomType(ReqAddRoomAndRoomTypeObj request)
        {
            if (request.RoomStat.ToUpper() != CommonConstant.ROOM_AVAILABLE &&
                request.RoomStat.ToUpper() != CommonConstant.ROOM_NOT_AVAILABLE)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[] { "Room Status" });
            }

            Room existingRoom = await context.Room
                .Where(q => q.RoomNumber == request.RoomNumber)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (existingRoom != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
            }

            Room newRoom = new Room
            {
                RoomNumber = request.RoomNumber,
                RoomTypeId = request.RoomTypeId,
                PricePerNight = request.PricePerNight,
                RoomStat = request.RoomStat,
                MaxCapacity = request.MaxCapacity
            };

            if (request.ConnectedRoomId != 0)
            {
                Room roomExist = await context.Room.Where(Q => Q.RoomId == request.ConnectedRoomId).FirstOrDefaultAsync();
                if (roomExist == null)
                {
                    string[] err = { request.ConnectedRoomId.ToString() };
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
                }

                Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
                if (parentRoom != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
                }

                newRoom.ParentRoom = roomExist;
                roomExist.ParentRoom = newRoom;
            }

            await repository.AddAsync(newRoom);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditRoomAndRoomType(ReqAddRoomAndRoomTypeObj request)
        {
            Room currRoom = await context.Room
                .Include(r => r.Room_RoomType) 
                .FirstOrDefaultAsync(r => r.RoomNumber == request.RoomNumber);

            if (currRoom == null)
            {
                string[] err = { "Room with number " + request.RoomNumber + " not found." };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if (request.RoomStat.ToUpper() != CommonConstant.ROOM_AVAILABLE &&
                request.RoomStat.ToUpper() != CommonConstant.ROOM_NOT_AVAILABLE)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[] { "Room Status" });
            }

            currRoom.RoomNumber = request.RoomNumber;
            currRoom.PricePerNight = request.PricePerNight;
            currRoom.RoomStat = request.RoomStat;
            currRoom.MaxCapacity = request.MaxCapacity;
            currRoom.RoomTypeId = request.RoomTypeId;

            if (request.ConnectedRoomId != 0)
            {
                Room connectedRoom = await context.Room
                    .FirstOrDefaultAsync(r => r.RoomId == request.ConnectedRoomId);

                if (connectedRoom == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                        new[] { $"Connected Room with ID {request.ConnectedRoomId} not found." });
                }

                bool isAlreadyConnected = await context.Room
                    .AnyAsync(r => r.ConnectedRoomId == request.ConnectedRoomId && r.RoomId != currRoom.RoomId);

                if (isAlreadyConnected)
                {
                    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN,
                        new[] { $"Room ID {request.ConnectedRoomId} is already connected to another room." });
                }

                currRoom.ConnectedRoomId = request.ConnectedRoomId;
            }
            else
            {
                currRoom.ConnectedRoomId = null; 
            }

            await repository.SaveChangesAsync();

        }

    }
}
