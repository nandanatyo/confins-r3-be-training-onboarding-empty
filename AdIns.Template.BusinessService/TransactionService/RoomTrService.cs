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
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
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
            IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoom(ReqAddRoomObj req)
        {
            bool roomExist = await context.Room.AnyAsync(x => x.RoomNumber == req.RoomNumber);

            if (roomExist)
                throw new Exception("Room number already exists");

            if (req.MaxCapacity > 4)
            {
                throw new AdInsCustomException(ExceptionConstant.MAX_CAPACITY_EXCEEDED,
                    new[] { "Room capacity is over" });
            }

            if (req.RoomStat != "AV" && req.RoomStat != "NA")
                throw new Exception("Room status must be AV or NA");

            if (req.ConnectedRoomId != null)
            {
                // cek room tujuan ada atau tidak
                Room connectedRoom = await context.Room
                    .FirstOrDefaultAsync(x => x.RoomId == req.ConnectedRoomId);

                if (connectedRoom == null)
                    throw new Exception("Connected room not found");

                // hitung koneksi room tujuan
                var connectedCountTarget = await context.Room
                    .Where(x => x.ConnectedRoomId == req.ConnectedRoomId)
                    .CountAsync();

                if (connectedCountTarget >= 2)
                    throw new Exception("Connected room cannot be more than 2 connections");
            }

            Room newRoom = new Room
            {
                RoomNumber = req.RoomNumber,
                RoomStat = "AV",
                RoomTypeId = req.RoomTypeId,
                PricePerNight = req.PricePerNight,
                MaxCapacity = req.MaxCapacity,
                ConnectedRoomId = req.ConnectedRoomId
            };

            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();

                // update balik koneksi room tujuan
                if (req.ConnectedRoomId != null)
                {
                    Room targetRoom = await context.Room
                        .FirstOrDefaultAsync(x => x.RoomId == req.ConnectedRoomId);

                    if (targetRoom.ConnectedRoomId == null)
                    {
                        targetRoom.ConnectedRoomId = newRoom.RoomId;
                        await context.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        public async Task EditRoom(ReqEditRoomObj req)
        {
            Room room = await context.Room.FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
                throw new Exception("Room not found");

            if (req.MaxCapacity > 4)
                throw new Exception("Max capacity cannot be more than 4 persons");

            if (req.RoomStat != "AV" && req.RoomStat != "NA")
                throw new Exception("Room status must be AV or NA");

            // PUTUSKAN KONEKSI LAMA
            if (room.ConnectedRoomId != null)
            {
                Room oldConnectedRoom = await context.Room
                    .FirstOrDefaultAsync(x => x.RoomId == room.ConnectedRoomId);

                if (oldConnectedRoom != null)
                {
                    oldConnectedRoom.ConnectedRoomId = null;
                }
            }

            // VALIDASI CONNECTED ROOM BARU
            if (req.ConnectedRoomId != null)
            {
                if (req.ConnectedRoomId == req.RoomId)
                    throw new Exception("Room cannot connect to itself");

                Room targetRoom = await context.Room
                    .FirstOrDefaultAsync(x => x.RoomId == req.ConnectedRoomId);

                if (targetRoom == null)
                    throw new Exception("Connected room not found");

                int connectionCount = await context.Room
                    .CountAsync(x => x.ConnectedRoomId == req.ConnectedRoomId);

                if (connectionCount >= 1)
                    throw new Exception("Connected room already has maximum connections");

                room.ConnectedRoomId = req.ConnectedRoomId;

                // UPDATE BALIK
                if (targetRoom.ConnectedRoomId == null)
                {
                    targetRoom.ConnectedRoomId = room.RoomId;
                }
            }
            else
            {
                room.ConnectedRoomId = null;
            }

            room.RoomNumber = req.RoomNumber;
            room.RoomStat = req.RoomStat;
            room.RoomTypeId = req.RoomTypeId;
            room.PricePerNight = req.PricePerNight;
            room.MaxCapacity = req.MaxCapacity;

            await context.SaveChangesAsync();
        }

        public async Task DeleteRoom(ReqDeleteRoomObj req)
        {
            Room room = await context.Room.FirstOrDefaultAsync(x => x.RoomNumber == req.Code);

            if (room == null)
                throw new Exception("Room not found");

            // PUTUSKAN ROOM YANG TERHUBUNG KE ROOM INI
            var connectedRooms = await context.Room
                .Where(x => x.ConnectedRoomId == room.RoomId)
                .ToListAsync();

            foreach (Room r in connectedRooms)
            {
                r.ConnectedRoomId = null;
            }

            // PUTUSKAN KONEKSI ROOM INI KE ROOM LAIN
            if (room.ConnectedRoomId != null)
            {
                Room targetRoom = await context.Room
                    .FirstOrDefaultAsync(x => x.RoomId == room.ConnectedRoomId);

                if (targetRoom != null)
                {
                    targetRoom.ConnectedRoomId = null;
                }
            }

            context.Room.Remove(room);

            await context.SaveChangesAsync();
        }
    }
}
