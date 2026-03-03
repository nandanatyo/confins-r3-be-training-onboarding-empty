using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Room;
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
    public class RoomTrService: BaseService, IRoomTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,Func<BaseDbContext, IRepository> repository): base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<Room> AddRoom(ReqAddEditRoomObj req)
        {
            // validasi MAX_CAPACITY tdk boleh >4 orang
            if(req.MaxCapacity > 4)
            {
                // throw error
                throw new AdInsCustomException(ExceptionConstant.MAX_CAPACITY);
            }

            // validasi kamar connected tdk > 2
            int countConnectedRoom = context.Room.Where(x=>x.ConnectedRoomId == req.ConnectedRoomId)
                .Count();
            if (countConnectedRoom > 2)
            {
                // throw error
            }

            // pembuatan model baru
            Room newRoom = new Room()
            {
                RoomNumber = req.RoomNumber,
                RoomStat = req.RoomStat,
                RoomTypeId = req.RoomTypeId,
                PricePerNight = req.PricePerNight,
                MaxCapacity = req.MaxCapacity,
                ConnectedRoomId = req.ConnectedRoomId,
            };
            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();
                return newRoom;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
        public async Task<Room> EditRoom(ReqAddEditRoomObj req)
        {
            // validasi MAX_CAPACITY tdk boleh >4 orang
            if (req.MaxCapacity > 4)
            {
                // throw error
                throw new AdInsCustomException(ExceptionConstant.MAX_CAPACITY);
            }

            // validasi kamar connected tdk > 2
            int countConnectedRoom = context.Room.Where(x => x.ConnectedRoomId == req.ConnectedRoomId)
                .Count();
            if (countConnectedRoom > 2)
            {
                // throw error
                throw new AdInsCustomException (ExceptionConstant.CONNECTED_ROOM_TRESPASSED);
            }

            // load room model
            Room currentRoom = context.Room.Where(x => x.RoomId == req.RoomId).FirstOrDefaultAsync().Result;
            if ( currentRoom == null)
            {
                throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
            }
            currentRoom.RoomNumber = req.RoomNumber;
            currentRoom.RoomStat = req.RoomStat;
            currentRoom.RoomTypeId = req.RoomTypeId;
            currentRoom.PricePerNight = req.PricePerNight;
            currentRoom.MaxCapacity = req.MaxCapacity;
            currentRoom.ConnectedRoomId = req.ConnectedRoomId;


            

            try
            {
                await repository.SaveChangesAsync();
                return currentRoom;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        public async Task<Room> DeleteRoom(ReqAddEditRoomObj req)
        {

            // load room model
            Room currentRoom = context.Room.Where(x => x.RoomId == req.RoomId).FirstOrDefaultAsync().Result;
            if (currentRoom == null)
            {
                throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
            }
            




            try
            {
                repository.Remove(currentRoom);
                await repository.SaveChangesAsync();
                return currentRoom;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
