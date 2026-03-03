using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public RoomTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IRoomTrObService iRoomTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        // ADD ROOM

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResRoomObj> AddRoom(ReqAddRoomObj req)
        {
            await ValidateRoom(req, null);

            Room newRoom = new Room()
            {
                RoomNumber = req.RoomNumber,
                RoomStat = req.RoomStat,
                RoomTypeId = req.RoomTypeId,
                PricePerNight = req.PricePerNight,
                MaxCapacity = req.MaxCapacity,
                ConnectedRoomId = req.ConnectedRoomId
            };

            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.ToString() ?? ex.Message);
            }

            return await MapToResponse(newRoom.RoomId);
        }

        // EDIT ROOM
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResRoomObj> EditRoom(ReqEditRoomObj req)
        {
            Room existingRoom = await iRoomTrObService.GetById(req.RoomId);

            if (existingRoom == null)
                throw new Exception("Room tidak ditemukan");

            await ValidateRoom(req, req.RoomId);

            existingRoom.RoomNumber = req.RoomNumber;
            existingRoom.RoomStat = req.RoomStat;
            existingRoom.RoomTypeId = req.RoomTypeId;
            existingRoom.PricePerNight = req.PricePerNight;
            existingRoom.MaxCapacity = req.MaxCapacity;
            existingRoom.ConnectedRoomId = req.ConnectedRoomId;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.ToString() ?? ex.Message);
            }

            return await MapToResponse(existingRoom.RoomId);
        }

        // DELETE ROOM
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqDeleteRoomObj req)
        {
            Room room = await iRoomTrObService.GetById(req.RoomId);

            if (room == null)
                throw new Exception("Room tidak terdaftar");

            bool hasActiveReservation =
                await iRoomTrObService.HasActiveReservation(req.RoomId);

            if (hasActiveReservation)
                throw new Exception("Room masih memiliki reservation aktif");

            repository.Remove(room);
            await repository.SaveChangesAsync();
        }

        // VALIDATION
        private async Task ValidateRoom(ReqAddRoomObj req, long? editingRoomId)
        {
            Room existingRoom = await iRoomTrObService.GetByRoomNumber(req.RoomNumber);

            if (existingRoom != null && existingRoom.RoomId != editingRoomId)
                throw new Exception("Room number already exists");

            if (req.MaxCapacity > 4)
                throw new Exception("Max capacity cannot be more than 4");

            if (req.RoomStat != "AV" && req.RoomStat != "NA")
                throw new Exception("ROOM_STAT must be AV or NA");

            if (!req.ConnectedRoomId.HasValue)
                return; 

            if (editingRoomId.HasValue && editingRoomId == req.ConnectedRoomId)
                throw new Exception("Room cannot connect to itself");

            Room targetRoom = await iRoomTrObService.GetById(req.ConnectedRoomId.Value);

            if (targetRoom == null)
                throw new Exception("Connected room not found");

            if (editingRoomId.HasValue)
            {
                int currentConnections = await iRoomTrObService
                    .CountConnections(editingRoomId.Value, editingRoomId);

                if (currentConnections >= 2)
                    throw new Exception("Room cannot have more than 2 connections");
            }

            int targetConnections = await iRoomTrObService
                .CountConnections(req.ConnectedRoomId.Value, editingRoomId);

            if (targetConnections >= 2)
                throw new Exception("Connected room already has maximum connections");
        }

        private async Task<ResRoomObj> MapToResponse(long roomId)
        {
            var room = await context.Room
                .Include(x => x.RoomType)
                .Include(x => x.ConnectedRoom)
                .FirstOrDefaultAsync(x => x.RoomId == roomId);

            return new ResRoomObj
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType?.RoomTypeName,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                ConnectedRoomId = room.ConnectedRoomId,
                ConnectedRoomNumber = room.ConnectedRoom?.RoomNumber
            };
        }
    }
}