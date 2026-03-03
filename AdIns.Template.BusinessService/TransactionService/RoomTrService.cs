using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
	public class RoomTrService: BaseService, IRoomTrService
	{
		private TemplateContext context;
		private IRepository repository;
        private readonly IRoomTrObjService iRoomTrObjService;

		public RoomTrService(TemplateContext _context, Func<BaseDbContext, IRepository> _repository, IHttpContextAccessor _iHttpContextAccessor, IRoomTrObjService _iRoomTrObjService): base(_iHttpContextAccessor)
		{
			this.context = _context;
			this.repository = _repository(context);
            this.iRoomTrObjService = _iRoomTrObjService;
		}

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoom(ReqAddRoomObj request)
		{
            ReqRoomByRoomNumberObj roomNumber = new ReqRoomByRoomNumberObj()
            {
                RoomNumber = request.RoomNumber
            };
            Room existingRoom = iRoomTrObjService.GetRoomByRoomNumber(roomNumber).Result;
            if (existingRoom != null)
            {
                throw new Exception("Room is already exist!");
            }

            // TODO: Validasi connected room
            var connectedRooms = request.ConnectedRoomId;
            var count = 0;
            ResListRoomObj requestList = iRoomTrObjService.GetListRoom().Result;
            foreach(ResRoomObj room in requestList.ListRoom)
            {
                if (room.ConnectedRoomId == connectedRooms)
                {
                    count += 1;
                }
            }
            if (count > 2)
            {
                throw new Exception("Connected rooms cannot be more than 2");
            }

            Room newRoom = new Room()
            {
                RoomNumber = request.RoomNumber,
                RoomStat = CommonConstant.ROOM_AVAILABLE,
                RoomTypeId = request.RoomTypeId,
                PricePerNight = request.PricePerNight,
                MaxCapacity = request.MaxCapacity,
                ConnectedRoomId = request.ConnectedRoomId
            };

            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();
            } catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task UpdateStatRoom(ReqUpdateStatRoomObj request)
        {
            ReqRoomByRoomNumberObj roomNumber = new ReqRoomByRoomNumberObj()
            {
                RoomNumber = request.RoomNumber
            };
            Room existingRoom = iRoomTrObjService.GetRoomByRoomNumber(roomNumber).Result;
            if (existingRoom == null)
            {
                throw new Exception("Room does not exist");
            }

            existingRoom.RoomStat = existingRoom.RoomStat == CommonConstant.ROOM_NOT_AVAILABLE ? CommonConstant.ROOM_AVAILABLE : CommonConstant.ROOM_NOT_AVAILABLE;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqDeleteRoomObj request)
        {
            ReqRoomByRoomNumberObj roomNumber = new ReqRoomByRoomNumberObj()
            {
                RoomNumber = request.RoomNumber
            };
            Room existingRoom = iRoomTrObjService.GetRoomByRoomNumber(roomNumber).Result;
            if (existingRoom == null)
            {
                throw new Exception("Room does not exist");
            }

            try
            {
                repository.Remove(existingRoom);
                await repository.SaveChangesAsync();
            } catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        } 
    }
}