using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public RoomTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRoomTrObService iRoomTrObService)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        // Add
        [Decorate(typeof(TransactionHandler))]
        public async Task<Room> AddRoom(ReqAddRoomObj req)
        {
            if (req.MaxCapacity > 4)
                throw new Exception("Max capacity tidak boleh lebih dari 4 orang");
            if (req.RoomStat != "AV" && req.RoomStat != "NA")
                throw new Exception("ROOM_STAT hanya boleh AV atau NA");

            Room connectedRoom = null;

            if (req.ConnectedRoomId.HasValue && req.ConnectedRoomId.Value != 0)
            {
                connectedRoom = await context.Set<Room>()
                    .FirstOrDefaultAsync(x => x.RoomId == req.ConnectedRoomId.Value);

                if (connectedRoom == null)
                    throw new Exception("Connected room tidak ditemukan");

                var totalConnected = await context.Set<Room>()
                    .CountAsync(x =>
                        x.ConnectedRoomId == req.ConnectedRoomId ||
                        x.RoomId == req.ConnectedRoomId);

                if (totalConnected >= 2)
                    throw new Exception("Tidak boleh lebih dari 2 kamar yang saling terkoneksi");
            }

            Room newRoom = new Room()
            {
                RoomNumber = req.RoomNumber,
                RoomStat = req.RoomStat,
                RoomTypeId = req.RoomTypeId,
                PricePerNight = req.PricePerNight,
                MaxCapacity = req.MaxCapacity,
                ConnectedRoomId = req.ConnectedRoomId == 0 ? null : req.ConnectedRoomId
            };

            await repository.AddAsync(newRoom);
            await repository.SaveChangesAsync();

            return newRoom;
        }

        // Edit
        [Decorate(typeof(TransactionHandler))]
        public async Task UpdateRoom(ReqEditRoomObj req)
        {
            var room = await context.Set<Room>()
                .FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
                throw new Exception("Room tidak ditemukan");

            room.RoomNumber = req.RoomNumber;
            room.RoomStat = req.RoomStat;
            room.RoomTypeId = req.RoomTypeId;
            room.PricePerNight = req.PricePerNight;
            room.MaxCapacity = req.MaxCapacity;
            room.ConnectedRoomId = req.ConnectedRoomId == 0 ? null : req.ConnectedRoomId;

            await repository.SaveChangesAsync();
        }

        // Delete
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqByIdObj req)
        {
            Room room = await iRoomTrObService.GetRoomById(req);

            if (room == null)
                throw new Exception("Room tidak ditemukan");

            context.Remove(room);
            await repository.SaveChangesAsync();
        }
    }
}
