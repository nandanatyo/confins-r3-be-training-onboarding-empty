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
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public RoomTrService(TemplateContext context,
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

            if (req.ConnectedRoomId.HasValue)
            {
                var connectedCount = context.Set<Room>()
                    .Count(r =>
                        r.RoomId == req.ConnectedRoomId ||
                        r.ConnectedRoomId == req.ConnectedRoomId
                    );

                if (connectedCount >= 2)
                {
                    throw new Exception("A room cannot have more than 2 connections");
                }
            }


            ReqByNameObj reqByNameObj = new ReqByNameObj()
            {
                name = req.RoomNumber
            };

            Room currentRoom = iRoomTrObService.GetRoomByName(reqByNameObj).Result;

            if (currentRoom != null)
            {
                //edit
                currentRoom.RoomNumber = req.RoomNumber;
                currentRoom.RoomStat = req.RoomStat;
                currentRoom.RoomTypeId = req.RoomTypeId;
                currentRoom.PricePerNight = req.PricePerNight;
                currentRoom.ConnectedRoomId = req.ConnectedRoomId;
            }
            else
            {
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

            // Kalo gada 
            if (currentRoom == null)
            {
                string[] err = { "roomNumber " + req.name };
                throw new Exception("Data Not Found");
            }

            // Delete 
            repository.Remove(currentRoom);

            // Save changes
            await repository.SaveChangesAsync();
        }
    }
}
