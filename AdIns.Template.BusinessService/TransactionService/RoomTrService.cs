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
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRoom(ReqAddEditRoomObj request)
        {
            if (request.MaxCapacity > 4)
                throw new Exception("Max capacity cannot be more than 4");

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
            }


                await repository.SaveChangesAsync();
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqAddEditRoomObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                Code = request.RoomNumber
            };

            Room currRoom = await iRoomTrObService.GetRoomByRoomNumber(reqByCode);


            if (currRoom == null)
            {
                string[] err = { "RoomNumber " + request.RoomNumber };
                throw new Exception("Room not found");
            }

            repository.Remove(currRoom);


            await repository.SaveChangesAsync();
        }
    }
}