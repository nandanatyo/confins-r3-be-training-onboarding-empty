using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public RoomTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRoomTrObService iRoomTrObService
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddAndEditRoom(ReqAddAndEditRoomObj req)
        {
            if (req.MaxCapacity > 4)
            {
                throw new Exception("Max Capacity cant be more than 4");
            }

            if (req.RoomStat != "AV" && req.RoomStat != "NA")
            {
                throw new Exception("RoomStat must be either AV or NA");
            }


            if (req.ConnectedRoomId.HasValue && req.ConnectedRoomId != 0)
            {
                long rootId = req.ConnectedRoomId.Value;

                // find root room
                var rootRoom = context.Set<Room>()
                    .FirstOrDefault(r => r.RoomId == rootId);

                if (rootRoom == null)
                {
                    throw new Exception("Connected Room not found");
                }

                // count all rooms connected to this root
                var connectedRooms = context.Set<Room>()
                    .Where(r => r.RoomId == rootId || r.ConnectedRoomId == rootId)
                    .ToList();

                if (connectedRooms.Count >= 3)
                {
                    throw new Exception("Maximum 3 connected rooms allowed");
                }
            }

            ReqByNameObj reqByNameObj = new ReqByNameObj()
            {
                name = req.RoomNumber
            };

            Room currentRoom = await iRoomTrObService.GetRoomByName(reqByNameObj);

            if (currentRoom != null)
            {
                // EDIT
                currentRoom.RoomNumber = req.RoomNumber;
                currentRoom.RoomStat = req.RoomStat;
                currentRoom.RoomTypeId = req.RoomTypeId;
                currentRoom.PricePerNight = req.PricePerNight;
                currentRoom.ConnectedRoomId = req.ConnectedRoomId;
            }
            else
            {
                // ADD
                Room newRoom = new Room()
                {
                    RoomNumber = req.RoomNumber,
                    RoomStat = req.RoomStat,
                    RoomTypeId = req.RoomTypeId,
                    PricePerNight = req.PricePerNight,
                    ConnectedRoomId = req.ConnectedRoomId
                };

                await repository.AddAsync(newRoom);
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqByNameObj req)
        {
            Room currentRoom = await iRoomTrObService.GetRoomByName(req);

            if (currentRoom == null)
            {
                throw new Exception("Data Not Found");
            }

            // remove connection from the parent
            if (currentRoom.ConnectedRoomId != null)
            {
                var parentRoom = context.Set<Room>()
                    .FirstOrDefault(r => r.RoomId == currentRoom.ConnectedRoomId);

                if (parentRoom != null)
                {
                    parentRoom.ConnectedRoomId = null;
                }
            }

            // remove rooms pointing to this room
            var connectedRooms = context.Set<Room>()
                .Where(r => r.ConnectedRoomId == currentRoom.RoomId)
                .ToList();

            foreach (var room in connectedRooms)
            {
                room.ConnectedRoomId = null;
            }

            repository.Remove(currentRoom);

            await repository.SaveChangesAsync();
        }
    }
}