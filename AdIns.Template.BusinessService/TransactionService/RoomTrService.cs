using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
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
        private readonly IRoomTrObService roomTrObService;

        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRoomTrObService roomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.roomTrObService = roomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoom(ReqAddEditRoomObj request)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj() 
            { 
                Id = request.RoomId ?? 0 
            }; 

            try
            {

                if (request.MaxCapacity > CommonConstant.MAX_CAPACITY)
                {
                    throw new Exception($"Max capacity cannot exceed {CommonConstant.MAX_CAPACITY} persons");
                }

                if (!IsValidRoomStatus(request.RoomStat))
                {
                    throw new Exception("Invalid room status. Use 'AV' for available or 'NA' for not available");
                }

                bool roomTypeExists = await context.RoomTypes
                    .AnyAsync(rt => rt.RoomTypeId == request.RoomTypeId);
                if (!roomTypeExists)
                {
                    throw new Exception("Room type not found");
                }

                if (request.ConnectedRoomId.HasValue)
                {
                    Room connectedRoom = await context.Rooms
                        .FirstOrDefaultAsync(r => r.RoomId == request.ConnectedRoomId.Value);

                    if (connectedRoom == null)
                    {
                        throw new Exception("Connected room not found");
                    }

                    int connectedCount = await roomTrObService.CountConnectedRooms(reqByIdObj);
                    if (connectedCount >= CommonConstant.MAX_CONNECTED_ROOMS)
                    {
                        throw new Exception($"Connected room cannot have more than {CommonConstant.MAX_CONNECTED_ROOMS} connections");
                    }
                }

                Room room = new Room()
                {
                    RoomNumber = request.RoomNumber,
                    RoomStat = request.RoomStat,
                    RoomTypeId = request.RoomTypeId,
                    PricePerNight = request.PricePerNight,
                    MaxCapacity = request.MaxCapacity,
                    ConnectedRoomId = request.ConnectedRoomId
                };

                await repository.AddAsync(room);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding room: {ex.Message}", ex);
            }
        }

        public async Task<Room> EditRoom(ReqAddEditRoomObj request)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = request.RoomId ?? 0
            };
            try
            {
                if (!request.RoomId.HasValue)
                {
                    throw new Exception("Room ID is required for edit");
                }

                Room room = await context.Rooms
                    .FirstOrDefaultAsync(r => r.RoomId == request.RoomId.Value);

                if (room == null)
                {
                    throw new Exception("Room not found");
                }

                if (request.MaxCapacity > CommonConstant.MAX_CAPACITY)
                {
                    throw new Exception($"Max capacity cannot exceed {CommonConstant.MAX_CAPACITY} persons");
                }

                if (!IsValidRoomStatus(request.RoomStat))
                {
                    throw new Exception("Invalid room status. Use 'AV' for available or 'NA' for not available");
                }

                bool roomTypeExists = await context.RoomTypes
                    .AnyAsync(rt => rt.RoomTypeId == request.RoomTypeId);
                if (!roomTypeExists)
                {
                    throw new Exception("Room type not found");
                }

                if (request.ConnectedRoomId.HasValue && request.ConnectedRoomId.Value != room.ConnectedRoomId)
                {
                    Room connectedRoom = await context.Rooms
                        .FirstOrDefaultAsync(r => r.RoomId == request.ConnectedRoomId.Value);
                    
                    if (connectedRoom == null)
                    {
                        throw new Exception("Connected room not found");
                    }

                    int connectedCount = await roomTrObService.CountConnectedRooms(reqByIdObj);
                    if (connectedCount >= CommonConstant.MAX_CONNECTED_ROOMS)
                    {
                        throw new Exception($"Connected room cannot have more than {CommonConstant.MAX_CONNECTED_ROOMS} connections");
                    }
                }

                room.RoomNumber = request.RoomNumber;
                room.RoomStat = request.RoomStat;
                room.RoomTypeId = request.RoomTypeId;
                room.PricePerNight = request.PricePerNight;
                room.MaxCapacity = request.MaxCapacity;
                room.ConnectedRoomId = request.ConnectedRoomId;

                await repository.SaveChangesAsync();

                return room;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error editing room: {ex.Message}", ex);
            }
        }

        public async Task DeleteRoom(ReqByIdObj req)
        {
            try
            {
                Room room = await context.Rooms
                    .FirstOrDefaultAsync(r => r.RoomId == req.Id);

                if (room == null)
                {
                    throw new Exception("Room not found");
                }

                bool hasReservations = await context.Reservations
                    .AnyAsync(res => res.RoomId == req.Id);

                if (hasReservations)
                {
                    throw new Exception("Cannot delete room with existing reservations");
                }

                repository.Remove(room);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting room: {ex.Message}", ex);
            }
        }

        private bool IsValidRoomStatus(string status)
        {
            return status == CommonConstant.ROOM_STATUS_AVAILABLE || 
                   status == CommonConstant.ROOM_STATUS_NOT_AVAILABLE;
        }
    }
}
