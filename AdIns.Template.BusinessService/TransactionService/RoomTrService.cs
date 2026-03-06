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
        private readonly IRoomTrObService iRoomTrObService;
        public RoomTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IRoomTrObService iRoomTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResRoomObj> AddRoom(ReqAddRoomObj request)
        {
            ReqByNumberObj reqByNumber = new ReqByNumberObj()
            {
                Number = request.RoomNumber
            };

            Room existingRoom = await iRoomTrObService.GetRoomByRoomNumber(reqByNumber);

            if (existingRoom != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NUMBER);
            }

            if (request.MaxCapacity > 4)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA);
            }

            if(request.RoomStat != "AV" && request.RoomStat != "NA")
            {
                throw new Exception("Status must be 'AV' (Available) or 'NA' (Not Available).");
            }

            if(request.ConnectedRoomId.HasValue)
            {
                int connectionCount = await context.Room
                    .CountAsync(x => x.ConnectedRoomId == request.ConnectedRoomId);
                if (connectionCount >= 2)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_DATA);
                }
            }

            var newRoom = new Room()
            {
                RoomNumber = request.RoomNumber,
                RoomStat = request.RoomStat,
                RoomTypeId = request.RoomTypeId,
                PricePerNight = request.PricePerNight,
                MaxCapacity = request.MaxCapacity,
                ConnectedRoomId = request.ConnectedRoomId,
            };

            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
            return new ResRoomObj
            {
                RoomId = newRoom.RoomId,
                RoomNumber = newRoom.RoomNumber,
                RoomStat = newRoom.RoomStat,
                RoomTypeId = newRoom.RoomTypeId,
                PricePerNight = newRoom.PricePerNight,
                MaxCapacity = newRoom.MaxCapacity,
                ConnectedRoomId = newRoom.ConnectedRoomId
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqByIdObj request)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.Id
            };

            Room room = await iRoomTrObService.GetRoomByRoomId(reqById);

            if (room == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                repository.Remove(room);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoomByRoomNumber(ReqByNumberObj request)
        {
            ReqByNumberObj reqByNumber = new ReqByNumberObj()
            {
                Number = request.Number
            };

            Room room = await iRoomTrObService.GetRoomByRoomNumber(reqByNumber);

            if (room == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                repository.Remove(room);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        public async Task<ResRoomObj> EditRoom(ReqEditRoomObj request)
        {
            ReqByNumberObj reqByNumber = new ReqByNumberObj()
            {
                Number = request.RoomNumber
            };

            Room existingRoom = await iRoomTrObService.GetRoomByRoomNumber(reqByNumber);

            if(existingRoom == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                existingRoom.RoomNumber = request.RoomNumber;
                existingRoom.RoomStat = request.RoomStat;
                existingRoom.RoomTypeId = request.RoomTypeId;
                existingRoom.PricePerNight = request.PricePerNight;
                existingRoom.MaxCapacity = request.MaxCapacity;
                existingRoom.ConnectedRoomId = request.ConnectedRoomId;

                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
            return new ResRoomObj
            {
                RoomId = existingRoom.RoomId,
                RoomNumber = existingRoom.RoomNumber,
                RoomStat = existingRoom.RoomStat,
                RoomTypeId = existingRoom.RoomTypeId,
                PricePerNight = existingRoom.PricePerNight,
                MaxCapacity = existingRoom.MaxCapacity,
                ConnectedRoomId = existingRoom.ConnectedRoomId
            };
        }
    }
}
