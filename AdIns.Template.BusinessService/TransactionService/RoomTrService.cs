using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRoomTypeTrObService iRoomTypeTrObService;

        public RoomTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRoomTrObService iRoomTrObService,
            IRoomTypeTrObService iRoomTypeTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
            this.iRoomTypeTrObService = iRoomTypeTrObService;
        }

        public async Task<int> GetTotalConnection(Room room)
        {
            int connection = await context.Room.CountAsync(x => x.ConnectedRoomId == room.RoomId);

            if (room.ConnectedRoomId != null)
            {
                connection++;
            }

            return connection;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRoom(ReqAddEditRoomObj req)
        {
            try
            {
                ReqByNumberObj reqByNumber = new ReqByNumberObj()
                {
                    Number = req.RoomNumber
                };

                Room currentRoom = await iRoomTrObService.GetRoomByNumber(reqByNumber);

                // check roomtypeid ada apa nggak dulu
                ReqByIdObj reqRoomTypeByIdObj = new ReqByIdObj()
                {
                    Id = req.RoomTypeId
                };

                RoomType currentRoomType = await iRoomTypeTrObService
                    .GetRoomTypeById(reqRoomTypeByIdObj);

                if (currentRoomType == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                        new[] { "RoomTypeId: " + req.RoomTypeId});
                }

                if (currentRoom != null)
                {
                    // edit
                    currentRoom.RoomStat = req.RoomStat;
                    currentRoom.RoomTypeId = req.RoomTypeId;
                    currentRoom.PricePerNight = req.PricePerNight;
                    currentRoom.MaxCapacity = req.MaxCapacity;
                    currentRoom.ConnectedRoomId = req.ConnectedRoomId;

                    if (currentRoom.MaxCapacity > 4)
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_MAX_CAPACITY);
                    }

                    if (currentRoom.ConnectedRoomId != null)
                    {
                        ReqByIdObj reqByIdObj = new ReqByIdObj()
                        {
                            Id = (long)req.ConnectedRoomId
                        };
                        Room connectedRoom = await iRoomTrObService.GetRoomById(reqByIdObj);
                        
                        if (connectedRoom == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                                new[] { "ConnectedRoomId: " + req.ConnectedRoomId });
                        }

                        if (await GetTotalConnection(currentRoom) > 2
                            || await GetTotalConnection(connectedRoom) + 1 > 2)
                        {
                            throw new AdInsCustomException(ExceptionConstant.ROOM_CONNECTION_LIMIT_EXCEEDED);
                        }
                    }

                    if (!(currentRoom.RoomStat.Equals(CommonConstant.ROOM_STAT_AV) 
                        || currentRoom.RoomStat.Equals(CommonConstant.ROOM_STAT_NA)))
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_ROOM_STAT);
                    }
                }
                else
                {
                    // add
                    Room newRoom = new Room()
                    {
                        RoomNumber = req.RoomNumber,
                        RoomStat = req.RoomStat,
                        RoomTypeId = req.RoomTypeId,
                        PricePerNight = req.PricePerNight,
                        MaxCapacity = req.MaxCapacity,
                        ConnectedRoomId = req.ConnectedRoomId
                    };

                    if (newRoom.MaxCapacity > 4)
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_MAX_CAPACITY);
                    }

                    if (newRoom.ConnectedRoomId != null)
                    {
                        ReqByIdObj reqByIdObj = new ReqByIdObj()
                        {
                            Id = (long)req.ConnectedRoomId
                        };
                        Room connectedRoom = await iRoomTrObService.GetRoomById(reqByIdObj);

                        if (connectedRoom == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                                new[] { "ConnectedRoomId: " + req.ConnectedRoomId });
                        }

                        if (await GetTotalConnection(connectedRoom) + 1 > 2)
                        {
                            throw new AdInsCustomException(ExceptionConstant.ROOM_CONNECTION_LIMIT_EXCEEDED);
                        }
                    }

                    if(!(newRoom.RoomStat.Equals(CommonConstant.ROOM_STAT_AV) 
                        || newRoom.RoomStat.Equals(CommonConstant.ROOM_STAT_NA)))
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_ROOM_STAT);
                    }

                    await repository.AddAsync(newRoom);
                }
                await repository.SaveChangesAsync();
            }catch(Exception ex)
            {
                throw;
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqDeleteRoomObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = req.RoomId
            };

            Room room = await iRoomTrObService.GetRoomById(reqByIdObj);
            if (room == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "RoomId: " + req.RoomId });
            }

            var rooms = await context.Room.Where(x => x.ConnectedRoomId == room.RoomId).ToListAsync();
            foreach(Room currentRoom in rooms)
            {
                currentRoom.ConnectedRoomId = null;
            }
            repository.Remove(room);
            await repository.SaveChangesAsync();
        }

        
    }
}
