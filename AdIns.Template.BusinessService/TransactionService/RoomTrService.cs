using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IRoomTrObService iRoomTrObService)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRoom(ReqAddEditRoomObj req)
        {
            ReqByNumberObj reqByNumberObj = new ReqByNumberObj()
            {
                number = req.RoomNumber
            };

            Room currentRoom = iRoomTrObService.GetRoomByRoomNumber(reqByNumberObj).Result;

            // Validasi capacity
            if (req.MaxCapacity > 4)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE);
            }

            if(req.ConnectedRoomId != 0)
            {
                int connectedCount = await context.Room.CountAsync
                    (r => r.ConnectedRoomId == req.ConnectedRoomId 
                    ||r.RoomId == req.ConnectedRoomId && r.ConnectedRoomId != null);

                if (connectedCount >= 2)
                    throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE);
            }
            

            if (currentRoom != null)
            {
                currentRoom.RoomStat = req.RoomStat;
                currentRoom.RoomTypeId = req.RoomTypeId;
                currentRoom.PricePerNight = req.PricePerNight;
                currentRoom.MaxCapacity = req.MaxCapacity;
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
                    MaxCapacity = req.MaxCapacity,
                    ConnectedRoomId = req.ConnectedRoomId,
                };
                await repository.AddAsync(newRoom);
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom (ReqDeleteRoomObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.RoomId
            };
            Room currentRoom = iRoomTrObService.GetRoomByRoomId(reqByIdObj).Result;

            if(currentRoom == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            var connectedRooms = await context.Room.Where(r => r.ConnectedRoomId == req.RoomId).ToListAsync();

            foreach (var room in connectedRooms)
            {
                room.ConnectedRoomId = 0;
            }

            repository.Remove(currentRoom);
            await repository.SaveChangesAsync();
        }
    }
}