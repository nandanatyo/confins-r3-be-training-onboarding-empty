using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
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

        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRoom(ReqAddEditRoomObj request)
        {
            try
            {
                if (request.MaxCapacity > 4)
                    throw new Exception("Max capacity cannot be more than 4");

                int connectedRoomCount = context.Room
            .Where(x => x.ConnectedRoomId == request.ConnectedRoom && x.RoomNumber != request.RoomNumber)
            .Count();

                if (connectedRoomCount >= 2)
                    throw new Exception("A room cannot be connected to more than 2 rooms");

                if (request.RoomStat != "AV" && request.RoomStat != "NA")
                    throw new Exception("Room status must be either 'AV' or 'NA'");

                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = request.RoomNumber
                };

                Room currRoom = await iRoomTrObService.GetRoomByRoomNumber(reqByCode);


                if (currRoom == null)
                {
                    Room newRoom = new Room()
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
                    // UPDATE
                    currRoom.RoomNumber = request.RoomNumber;
                    currRoom.RoomStat = request.RoomStat;
                    currRoom.PricePerNight = request.PricePerNight;
                    currRoom.MaxCapacity = request.MaxCapacity;
                    currRoom.RoomTypeId = request.RoomType;
                    currRoom.ConnectedRoomId = request.ConnectedRoom;
                }


                await repository.SaveChangesAsync();
            }
            catch (Exception x)
            {

                throw x;
            }
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqByCodeObj request)
        {

            Room currRoom = await iRoomTrObService.GetRoomByRoomNumber(request);


            if (currRoom == null)
            {
                string[] err = { "RoomNumber " + currRoom.RoomNumber };
                throw new Exception("Room not found");
            }


            var rooms = await context.Room.Where(x => x.ConnectedRoomId == currRoom.RoomId).ToListAsync();

            foreach (Room currentRoom in rooms)

            {

                currentRoom.ConnectedRoomId = null;

            }


            repository.Remove(currRoom);


            await repository.SaveChangesAsync();
        }
    }
}