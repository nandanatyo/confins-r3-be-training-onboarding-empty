using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private IRoomTrObService iRoomTrObService;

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

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRoom(ReqAddRoomObj req)
        {

            // VALIDASI ROOM EXIST
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = req.RoomNumber
            };

            Room currentRoom = iRoomTrObService.GetRoomByRoomCode(reqByCodeObj);

            // VALIDASI ROOM STATUS
            if (req.RoomStat != "AV" && req.RoomStat != "NA")
            {
                string[] err = { "RoomStat hanya boleh AV atau NA" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            // VALIDASI MAX CAPACITY
            if (req.MaxCapacity > 4)
            {
                string[] err = { "MaxCapacity tidak boleh lebih dari 4" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            // VALIDASI CONNECTED ROOM
            if (req.ConnectedRoomId != null)
            {
                var totalConnection = context.Room
                    .Where(x => x.ConnectedRoomId == req.ConnectedRoomId)
                    .Count();

                if (totalConnection >= 2)
                {
                    string[] err = { "Connected room tidak boleh lebih dari 2 koneksi" };
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
                }
            }

            // BUSINESS LOGIC

            if (currentRoom != null)
            {
                // UPDATE
                currentRoom.RoomStat = req.RoomStat;
                currentRoom.RoomTypeID = req.RoomTypeID;
                currentRoom.PricePerNight = req.PricePerNight;
                currentRoom.MaxCapacity = req.MaxCapacity;
                currentRoom.ConnectedRoomId = req.ConnectedRoomId;
            }
            else
            {
                // ADD
                Room newRoom = new Room()
                {
                    RoomNumber = req.RoomNumber,
                    RoomStat = req.RoomStat,
                    RoomTypeID = req.RoomTypeID,
                    PricePerNight = req.PricePerNight,
                    MaxCapacity = req.MaxCapacity,
                    ConnectedRoomId = req.ConnectedRoomId
                };

                await repository.AddAsync(newRoom); //nambah room ke repository
            }

            try
            {
                           await repository.SaveChangesAsync(); //ini buat sve ke db nya
 
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        // DELETE ROOM
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(long roomId)
        {
            var room = context.Room
                .Where(x => x.RoomID == roomId)
                .FirstOrDefault();

            if (room == null)
            {
                string[] err = { "RoomId " + roomId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            repository.Remove(room);
            await repository.SaveChangesAsync();
        }
    }
}