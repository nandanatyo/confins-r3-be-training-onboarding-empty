using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;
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
        public async Task AddRoomType(ReqAddRoomTypeObj req)
        {
            RoomType newRoomType = new RoomType()
            {
                RoomTypeCode = req.RoomTypeCode,
                RoomTypeName = req.RoomTypeName,
                IsActive = "1"
            };

            try
            {
                await repository.AddAsync(newRoomType);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoom(ReqAddRoomObj req)
        {
            //  Validasi MAX_CAPACITY tidak boleh lebih dari 4 orang
            if(req.MaxCapacity > 4)
            {
                throw new Exception("AddRoom ERROR MaxCapacity melebihi 4 orang: " + req.MaxCapacity.ToString());
            }

            //  Validasi koneksi kamar tidak lebih dari 2
            if(req.ConnectedRoomId > 0)
            {
                ReqByIdObj reqConnectedId = new ReqByIdObj() { Id = (long) req.ConnectedRoomId };
                ResListRoomObj listConnectedRoom = iRoomTrObService.GetConnectedRooms(reqConnectedId).Result;
                if(listConnectedRoom.ListRoom.Count >= 2)
                {
                    throw new Exception("AddRoom ERROR koneksi lebih dari 2 ConnectedRoomId: " + req.ConnectedRoomId.ToString());
                }
            }

            //  Validasi ROOM_TYPE_ID
            ReqByIdObj reqById = new ReqByIdObj() { Id = req.RoomTypeId };
            RoomType roomType = iRoomTrObService.GetRoomType(reqById).Result;
            if(roomType == null)
            {
                throw new Exception("AddRoom ERROR RoomTypeId tidak exist: " + req.RoomTypeId.ToString());
            }

            Room newRoom = new Room()
            {
                RoomNumber = req.RoomNumber,
                RoomStat = "AV",
                RoomTypeId = req.RoomTypeId,
                PricePerNight = req.PricePerNight,
                MaxCapacity = req.MaxCapacity,
                ConnectedRoomId = req.ConnectedRoomId==0? null : req.ConnectedRoomId
            };

            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditRoom(ReqEditRoomObj req)
        {
            //  Validasi ROOM_STAT hanya bisa AV atau NA
            String[] status = { "AV", "NA" };
            if(!status.Contains(req.RoomStat))
            {
                throw new Exception("EditRoom ERROR hanya bisa AV atau NA RoomStat: " + req.RoomStat);
            }
            
            //  Validasi MAX_CAPACITY tidak boleh lebih dari 4 orang
            if (req.MaxCapacity > 4)
            {
                throw new Exception("EditRoom ERROR MaxCapacity melebihi 4 orang: " + req.MaxCapacity.ToString());
            }

            //  Validasi koneksi kamar tidak lebih dari 2
            if (req.ConnectedRoomId > 0)
            {
                ReqByIdObj reqConnectedId = new ReqByIdObj() { Id = (long)req.ConnectedRoomId };
                ResListRoomObj listConnectedRoom = iRoomTrObService.GetConnectedRooms(reqConnectedId).Result;
                if (listConnectedRoom.ListRoom.Count >= 2)
                {
                    throw new Exception("EditRoom ERROR koneksi lebih dari 2 ConnectedRoomId: " + req.ConnectedRoomId.ToString());
                }
            }

            //  Validasi ROOM_TYPE_ID
            ReqByIdObj reqById = new ReqByIdObj() { Id = req.RoomTypeId };
            RoomType roomType = iRoomTrObService.GetRoomType(reqById).Result;
            if (roomType == null)
            {
                throw new Exception("EditRoom ERROR RoomTypeId tidak exist: " + req.RoomTypeId.ToString());
            }

            ReqByIdObj reqRoomId = new ReqByIdObj() { Id = req.RoomId };
            Room room = iRoomTrObService.GetRoom(reqRoomId).Result;
            if(room == null)
            {
                throw new Exception("EditRoom ERROR data tidak exist RoomId: " + req.RoomId.ToString());
            }

            room.RoomNumber = req.RoomNumber;
            room.RoomStat = req.RoomStat;
            room.RoomTypeId = req.RoomTypeId;
            room.PricePerNight = req.PricePerNight;
            room.MaxCapacity = req.MaxCapacity;
            room.ConnectedRoomId = req.ConnectedRoomId;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqDeleteRoomObj req)
        {
            ReqByIdObj reqRoomId = new ReqByIdObj() { Id = req.RoomId };
            Room room = iRoomTrObService.GetRoom(reqRoomId).Result;
            if (room == null)
            {
                throw new Exception("EditRoom ERROR data tidak exist RoomId: " + req.RoomId.ToString());
            }

            try
            {
                repository.Remove(room);
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }
    }
}
