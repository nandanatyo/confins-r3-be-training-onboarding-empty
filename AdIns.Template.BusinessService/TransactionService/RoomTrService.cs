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
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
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

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRoom(ReqAddEditRoomObj request)
        {
            if (request.MaxCapacity > 4)
                throw new Exception("Max capacity cannot be more than 4");

            if (request.RoomStat != "AV" && request.RoomStat != "NA")
                throw new Exception("Room status must be either 'AV' or 'NA'");

            // Check connected room constraints
            int connectedRoomCount = await context.Room
                .Where(x => x.ConnectedRoomId == request.ConnectedRoom && x.RoomNumber != request.RoomNumber)
                .CountAsync();

            if (connectedRoomCount >= 2)
                throw new Exception("A room cannot be connected to more than 2 rooms");

            // Use the interface method to get existing room
            Room currRoom = await iRoomTrObService.GetRoomByRoomNumber(request.RoomNumber);

            if (currRoom == null)
            {
                // ADD
                Room newRoom = new Room
                {
                    RoomNumber = request.RoomNumber,
                    RoomStat = request.RoomStat,
                    PricePerNight = request.PricePerNight,
                    MaxCapacity = request.MaxCapacity,
                    RoomTypeId = request.RoomType,
                    ConnectedRoomId = request.ConnectedRoom
                };

                await repository.AddAsync(newRoom);
            }
            else
            {
                // EDIT
                currRoom.RoomNumber = request.RoomNumber;
                currRoom.RoomStat = request.RoomStat;
                currRoom.PricePerNight = request.PricePerNight;
                currRoom.MaxCapacity = request.MaxCapacity;
                currRoom.RoomTypeId = request.RoomType;
                currRoom.ConnectedRoomId = request.ConnectedRoom;
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqByCodeObj request)
        {
            Room currRoom = await iRoomTrObService.GetRoomByRoomNumber(request.Code);

            if (currRoom == null)
                throw new Exception($"Room not found with RoomNumber {request.Code}");

            // Disconnect connected rooms
            var connectedRooms = await context.Room
                .Where(x => x.ConnectedRoomId == currRoom.RoomId)
                .ToListAsync();

            foreach (var room in connectedRooms)
            {
                room.ConnectedRoomId = null;
            }

            repository.Remove(currRoom);
            await repository.SaveChangesAsync();
        }
    }
}