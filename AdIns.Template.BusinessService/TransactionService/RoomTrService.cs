using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.General;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRoomTypeTrObService iRoomTypeTrObService;

        public RoomTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IRoomTrObService iRoomTrObService
,           IRoomTypeTrObService iRoomTypeTrObService) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
            this.iRoomTypeTrObService = iRoomTypeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Room> AddRoom(ReqAddRoomObj request)
        {
            if (request == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Request is empty" });
            }
            if(request.MaxCapacity > 4 || request.MaxCapacity < 1)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Capacity must in range 1-4" });
            }
            if(request.RoomStat != "AV" && request.RoomStat != "NA")
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Room Status must AV or NA" });
            }
            ReqByIdObj reqId = new()
            {
                Id = request.RoomTypeId
            };
            RoomType roomType = await iRoomTypeTrObService.GetRoomTypeById(reqId);
            if (roomType == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Room Type not found" });
            }
            ReqByNumberObj reqNumber = new()
            {
                Number = request.RoomNumber
            };
            ResRoomWithTypeIdObj existing = await iRoomTrObService.GetRoomByRoomNumber(reqNumber);
            if(existing != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, new[] { "Room number duplicate" });
            }
            Room newRoom;
            if(request.ConnectedRoomId != null)
            {
                ReqByIdObj reqConnId = new()
                {
                    Id = (long)request.ConnectedRoomId
                };
                List<Room> connectedRooms = await iRoomTrObService.GetRoomListByConnectedId(reqConnId);
                if (connectedRooms.Count >= 2)
                {
                    throw new AdInsCustomException(ExceptionConstant.LIMIT_REACHED, new[] { "Connected rooms maxed" });
                }
                newRoom = new()
                {
                    RoomNumber = request.RoomNumber,
                    RoomTypeId = request.RoomTypeId,
                    MaxCapacity = request.MaxCapacity,
                    RoomStat = request.RoomStat,
                    PricePerNight = request.PricePerNight,
                    ConnectedRoomId = request.ConnectedRoomId
                };
            }
            else
            {
                newRoom = new()
                {
                    RoomNumber = request.RoomNumber,
                    RoomTypeId = request.RoomTypeId,
                    MaxCapacity = request.MaxCapacity,
                    RoomStat = request.RoomStat,
                    PricePerNight = request.PricePerNight,
                    ConnectedRoomId = null
                };
            }
            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();
                return newRoom;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditRoom(ReqEditRoomObj request)
        {
            if (request == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Request is empty" });
            }
            if (request.MaxCapacity > 4 || request.MaxCapacity < 1)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Capacity must in range 1-4" });
            }
            if (request.RoomStat != "AV" && request.RoomStat != "NA")
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Room Status must AV or NA" });
            }
            ReqByIdObj reqId = new()
            {
                Id = request.RoomId
            };
            Room room = await iRoomTrObService.GetRoomById(reqId);
            if(room == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Room not found" });
            }
            ReqByNumberObj reqNumber = new()
            {
                Number = request.RoomNumber
            };
            ResRoomWithTypeIdObj existing = await iRoomTrObService.GetRoomByRoomNumber(reqNumber);
            if(existing == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Room not found" });
            }
            if (existing != null && existing.RoomId != request.RoomId)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, new[] { "Room number duplicate" });
            }
            if(request.ConnectedRoomId != null)
            {
                ReqByIdObj reqConnId = new()
                {
                    Id = (long)request.ConnectedRoomId
                };
                List<Room> connectedRooms = await iRoomTrObService.GetRoomListByConnectedId(reqConnId);
                if (connectedRooms.Count >= 2)
                {
                    throw new AdInsCustomException(ExceptionConstant.LIMIT_REACHED, new[] { "Connected rooms maxed" });
                }
            }
            room.RoomNumber = String.IsNullOrWhiteSpace(request.RoomNumber) ? room.RoomNumber : request.RoomNumber;
            room.RoomTypeId = request.RoomTypeId;
            room.MaxCapacity = request.MaxCapacity;
            room.PricePerNight = request.PricePerNight;
            room.RoomStat = String.IsNullOrWhiteSpace(request.RoomStat) ? room.RoomStat : request.RoomStat;
            room.ConnectedRoomId = request.ConnectedRoomId;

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
        public async Task DeleteRoom(ReqByIdObj request)
        {
            if (request == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Request is empty." });
            }
            Room room = await iRoomTrObService.GetRoomById(request);
            if(room == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Room not found" });
            }
            try
            {
                repository.Remove(room);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
