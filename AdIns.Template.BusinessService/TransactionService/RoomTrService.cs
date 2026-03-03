using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }
        [Decorate(typeof(TransactionHandler))]

        public async Task<Room> AddRoom(ReqAddRoomObj request)
        {
            RoomType currentRoomType = await iRoomTrObService.GetRoomTypeByCode(new ReqByCodeObj { code = request.RoomTypeCode });
            if (currentRoomType == null)
                throw new Exception("Room Type does not exists");

            Room currentRoom = await iRoomTrObService.GetRoomByNo(new ReqByCodeObj { code = request.RoomNumber });
            if (currentRoom != null)
                throw new Exception("Room number already exists");

            if (request.MaxCapacity > 4 || request.MaxCapacity <= 0)
                throw new Exception("Maximum capacity cannot exceed 4");

            if (request.RoomStat != "AV" && request.RoomStat != "NA")
                throw new Exception("Room status must be 'AV' or 'NA'");

            Room connectedRoom = null;

            Room newRoom = new Room()
            {
                RoomNumber = request.RoomNumber,
                RoomStat = request.RoomStat,
                RoomTypeId = currentRoomType.RoomTypeId,
                PricePerNight = request.PricePerNight,
                MaxCapacity = request.MaxCapacity,
            };


            if (request.ConnectedRoomId > 0)
            {
                connectedRoom = await iRoomTrObService.GetRoomById(new ReqByIdObj { id = request.ConnectedRoomId });
                if (connectedRoom == null)
                    throw new Exception("Connecting Room Id does not exists");

                if (connectedRoom.ConnectedRoomId != null)
                    throw new Exception("The room is already connected to another room");

                newRoom.ConnectedRoomId = request.ConnectedRoomId;
            }

            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();

                if (connectedRoom != null)
                {
                    connectedRoom.ConnectedRoomId = newRoom.RoomId;
                    await repository.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

            return newRoom;
        }

        public async Task<Room> UpdRoom(ReqUpdRoomObj request)
        {
            RoomType currentRoomType = await iRoomTrObService.GetRoomTypeByCode(new ReqByCodeObj { code = request.RoomTypeCode });
            if (currentRoomType == null)
                throw new Exception("Room Type does not exists");

            Room currentRoom = await iRoomTrObService.GetRoomByNo(new ReqByCodeObj { code = request.RoomNumber });
            if (currentRoom == null)
                throw new Exception("Room number does not exists");

            var oldConnectedRoomId = currentRoom.ConnectedRoomId;

            if (request.MaxCapacity > 4 || request.MaxCapacity <= 0)
                throw new Exception("Maximum capacity cannot exceed 4");

            if (request.RoomStat != "AV" && request.RoomStat != "NA")
                throw new Exception("Room status must be AV or NA");

            currentRoom.RoomNumber = request.RoomNumber;
            currentRoom.RoomStat = request.RoomStat;
            currentRoom.RoomTypeId = currentRoomType.RoomTypeId;
            currentRoom.PricePerNight = request.PricePerNight;
            currentRoom.MaxCapacity = request.MaxCapacity;

            if (request.ConnectedRoomId <= 0)
            {
                var oldConnectedRoom = await context.Room.FirstOrDefaultAsync(r => r.RoomId == oldConnectedRoomId);
                if (oldConnectedRoom != null)
                {
                    oldConnectedRoom.ConnectedRoomId = null;
                }
                currentRoom.ConnectedRoomId = null;
            }
            else if (request.ConnectedRoomId != oldConnectedRoomId)
            {
                Room NewConnectedRoom = await iRoomTrObService.GetRoomById(new ReqByIdObj { id = request.ConnectedRoomId });
                if (NewConnectedRoom == null)
                    throw new Exception("New Connecting Room Id does not exists");

                if (NewConnectedRoom.ConnectedRoomId != null)
                    throw new Exception("The room is already connected to another room");

                var oldConnectedRoom = await context.Room.FirstOrDefaultAsync(r => r.RoomId == oldConnectedRoomId);
                if (oldConnectedRoom != null)
                {
                    oldConnectedRoom.ConnectedRoomId = null;
                }

                NewConnectedRoom.ConnectedRoomId = currentRoom.RoomId;
                currentRoom.ConnectedRoomId = request.ConnectedRoomId;
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

            return currentRoom;
        }

        public async Task DelRoom(ReqDelRoomObj request)
        {
            Room currentRoom = await iRoomTrObService.GetRoomByNo(new ReqByCodeObj { code = request.RoomNumber });
            if (currentRoom == null)
                throw new Exception("Room number does not exists");

            var connectedRoom = context.Room.Where(x => x.ConnectedRoomId == currentRoom.RoomId).FirstOrDefaultAsync().Result;

            try
            {
                if (connectedRoom != null)
                {
                    connectedRoom.ConnectedRoomId = null;
                }

                repository.Remove(currentRoom);
                await repository.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
