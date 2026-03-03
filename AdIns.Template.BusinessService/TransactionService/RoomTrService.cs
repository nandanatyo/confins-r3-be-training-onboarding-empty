using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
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

        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }
        [Decorate(typeof(TransactionHandler))]

        public async Task AddRoom(ReqAddRoomObj request)
        {
            ReqByCodeObj req = new ReqByCodeObj()
            {
                code = request.RoomTypeCode
            };

            RoomType currentRoomType = await iRoomTrObService.GetRoomTypeByCode(req);
            if (currentRoomType == null)
            {
                throw new Exception("Room Type does not exists");
            }

            if (request.MaxCapacity > 4 || request.MaxCapacity <= 0)
            {
                throw new Exception("Maximum capacity cannot exceed 4");
            }

            if (request.RoomStat != "AV" && request.RoomStat != "NA")
            {
                throw new Exception("Room status must be 'AV' or 'NA'");
            }

            Room newRoom = new Room()
            {
                RoomNumber = request.RoomNumber,
                RoomStat = request.RoomStat,
                RoomTypeId = currentRoomType.RoomTypeId,
                PricePerNight = request.PricePerNight,
                MaxCapacity = request.MaxCapacity,
            };


            if (request.ConnectedRoomId > 0)
            {
                ReqByIdObj reqRoomId = new ReqByIdObj()
                {
                    id = request.ConnectedRoomId
                };

                Room currentRoom = await iRoomTrObService.GetRoomById(reqRoomId);
                if (currentRoom == null)
                {
                    throw new Exception("Connecting Room Id does not exists");
                }

                if (currentRoom.ConnectedRoomId != null)
                {
                    throw new Exception("The room is already connected to another room");
                }

                newRoom.ConnectedRoomId = request.ConnectedRoomId;
            }

            try
            {
                await repository.AddAsync(newRoom);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

            if (request.ConnectedRoomId > 0)
            {
                ReqByIdObj reqRoomId = new ReqByIdObj()
                {
                    id = request.ConnectedRoomId
                };

                Room currentRoom = await iRoomTrObService.GetRoomById(reqRoomId);
                if (currentRoom == null)
                {
                    throw new Exception("Connecting Room Id does not exists");
                }

                if (currentRoom.ConnectedRoomId != null)
                {
                    throw new Exception("The room is already connected to another room");
                }

                currentRoom.ConnectedRoomId = newRoom.RoomId;
                await repository.SaveChangesAsync();
            }
        }
    }
}
