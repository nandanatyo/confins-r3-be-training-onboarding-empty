using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomService;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using NPOI.SS.Formula.Functions;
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
            IRoomTrObService iRoomTrObService
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        public async Task<ResRoomObj> AddRoom(ReqAddRoomObj req)
        {
            if (req.MaxCapacity > 4)
                throw new Exception("Max capacity cannot be more than 4");

            if (req.RoomStat != "AV" && req.RoomStat != "NA")
                throw new Exception("RoomStat must be AV or NA");

            var roomTypeExists = await iRoomTrObService.RoomTypeExists(
                new ReqByIdObj { id = req.RoomTypeId });

            if (!roomTypeExists)
                throw new Exception("RoomType not found");

            var roomNumberExists = await iRoomTrObService.RoomNumberExists(
                new ReqByCodeObj { code = req.RoomNumber });

            if (roomNumberExists)
                throw new Exception("Room number already exists");

            if (req.ConnectedRoomId.HasValue)
            {
                var connectedExists = await iRoomTrObService.Exists(
                    new ReqByIdObj { id = req.ConnectedRoomId.Value });

                if (!connectedExists)
                    throw new Exception("Connected room not found");

                var count = await iRoomTrObService.CountConnectedRooms(
                    new ReqByIdObj { id = req.ConnectedRoomId.Value });

                if (count >= 2)
                    throw new Exception("Connected room already has 2 connections");
            }

            var room = new Room
            {
                RoomNumber = req.RoomNumber,
                RoomStat = req.RoomStat,
                RoomTypeId = req.RoomTypeId,
                PricePerNight = req.PricePerNight,
                MaxCapacity = req.MaxCapacity,
                ConnectedRoomId = req.ConnectedRoomId,

                UsrCrt = "[No User]",
                UsrUpd = "[No User]",
                DtmCrt = DateTime.Now,
                DtmUpd = DateTime.Now,
                IntegrityValue = Guid.NewGuid().ToString()
            };

            try
            {
                await iRoomTrObService.Insert(room);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            return new ResRoomObj
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                ConnectedRoomId = room.ConnectedRoomId
            };
        }

        public async Task<ResRoomObj> UpdateRoom(ReqUpdateRoomObj req)
        {
            var existing = await iRoomTrObService.GetById(
                            new ReqByIdObj { id = req.RoomId });

            if (existing == null)
                throw new Exception("Room not found");

            var roomTypeExists = await iRoomTrObService.RoomTypeExists(
                                    new ReqByIdObj { id = req.RoomTypeId });

            if (!roomTypeExists)
                throw new Exception("RoomType not found");

            if (req.MaxCapacity > 4)
                throw new Exception("Max capacity cannot be more than 4");

            if (req.RoomStat != "AV" && req.RoomStat != "NA")
                throw new Exception("RoomStat must be AV or NA");

            Room connectedRoom = null;

            if (req.ConnectedRoomId != null)
            {
                if (req.ConnectedRoomId == req.RoomId)
                    throw new Exception("Room cannot connect to itself");

                connectedRoom = await iRoomTrObService.GetById(
                                    new ReqByIdObj { id = req.ConnectedRoomId.Value });

                if (connectedRoom == null)
                    throw new Exception("Connected room not found");

                if (connectedRoom.ConnectedRoomId != null &&
                    connectedRoom.ConnectedRoomId != req.RoomId)
                    throw new Exception("Selected room already connected to another room");
            }

            if (existing.ConnectedRoomId != null &&
                existing.ConnectedRoomId != req.ConnectedRoomId)
            {
                var oldConnected = await iRoomTrObService.GetById(
                                    new ReqByIdObj { id = existing.ConnectedRoomId.Value });

                if (oldConnected != null)
                {
                    oldConnected.ConnectedRoomId = null;
                    await iRoomTrObService.Update(oldConnected);
                }
            }

            existing.RoomNumber = req.RoomNumber;
            existing.RoomStat = req.RoomStat;
            existing.RoomTypeId = req.RoomTypeId;
            existing.PricePerNight = req.PricePerNight;
            existing.MaxCapacity = req.MaxCapacity;
            existing.ConnectedRoomId = req.ConnectedRoomId;

            existing.UsrUpd = "[No User]";
            existing.DtmUpd = DateTime.Now;
            existing.IntegrityValue = Guid.NewGuid().ToString();

            try
            {
                await iRoomTrObService.Update(existing);

                if (connectedRoom != null)
                {
                    connectedRoom.ConnectedRoomId = existing.RoomId;
                    await iRoomTrObService.Update(connectedRoom);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            return new ResRoomObj
            {
                RoomId = existing.RoomId,
                RoomNumber = existing.RoomNumber,
                RoomStat = existing.RoomStat,
                RoomTypeId = existing.RoomTypeId,
                PricePerNight = existing.PricePerNight,
                MaxCapacity = existing.MaxCapacity,
                ConnectedRoomId = existing.ConnectedRoomId
            };
        }

        public async Task DeleteRoom(ReqByIdObj req)
        {
            var existing = await iRoomTrObService.GetById(req);

            if (existing == null)
                throw new Exception("Room not found");

            var isUsed = await iRoomTrObService.IsRoomUsedInReservation(req);

            if (isUsed)
                throw new Exception("Room is used in reservation");

            try
            {
                await iRoomTrObService.Remove(existing);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        //public async Task<ResRoomServiceObj> AddRoomService(ReqAddRoomServiceObj req)
        //{
        //    if (string.IsNullOrEmpty(req.ServiceDescr))
        //        throw new Exception("Service description is required");

        //    if (req.ServicePrice <= 0)
        //        throw new Exception("Service price must be greater than zero");

        //    return await iRoomTrObService.AddRoomService(req);
        //}
    }
}
