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
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRepository repository;
        private readonly TemplateContext context;
        public RoomTrService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor,
            Func<BaseDbContext, IRepository> repository, IRoomTrObService iRoomTrObService) : base(iHttpContextAssesor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoom(ReqAddRoomObj request)
        {
            ReqByNoObj reqByNoObj = new ReqByNoObj
            {
                No = request.RoomNumber
            };

            //cek apakah room number sudah ada atau belum di Room
            Room room = iRoomTrObService.GetRoomByRoomNumber(reqByNoObj).Result;

            if(room != null)
            {
                throw new Exception("Room number already exists");
            }

            //validasi max capacity tidak boleh lebih dari 4 orang
            if(request.MaxCapacity> 4)
            {
                throw new Exception("Max capacity cannot be more than 4");
            }

            //validasi room stat harus AV atau NA
            if(request.RoomStat != "AV" && request.RoomStat != "NA")
            {
                throw new Exception("Room stat must be AV or NA");
            }

            //masukkan data baru
            Room newRoom = new Room()
            {
                RoomNumber = request.RoomNumber,
                RoomStat = request.RoomStat ,
                PricePerNight = request.PricePerNight,
                MaxCapacity = request.MaxCapacity,
                RoomTypeId = request.RoomTypeId
             };

            // simpan data baru
            try
            {
               await repository.AddAsync(newRoom);
               await repository.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditRoom(ReqEditRoomObj request)
        {
            try
            {
                //masukkin request ke object
                ReqByNoObj reqByNoObj = new ReqByNoObj
                {
                    No = request.RoomNumber
                };
                //validasi apakah room number sudah ada atau belum di Room, kalau belum berarti throw exception
                Room room = await iRoomTrObService.GetRoomByRoomNumber(reqByNoObj);
                if (room == null)
                {
                    throw new Exception("Room number not found");
                }
                else
                {
                    room.RoomNumber = request.RoomNumber;
                    room.RoomStat = request.RoomStat;
                    room.PricePerNight = request.PricePerNight;
                    room.MaxCapacity = request.MaxCapacity;
                    room.RoomTypeId = request.RoomTypeId;

                    await repository.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

        }
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRoom(ReqDelRoomObj request)
        {
            try
            {
                //masukkan ke object dulu
                ReqByNoObj reqByNoObj = new ReqByNoObj()
                {
                    No = request.RoomNumber
                };
                //validasi room number ada atau tidak
                Room room = await iRoomTrObService.GetRoomByRoomNumber(reqByNoObj);
                if (room == null)
                {
                    throw new Exception("Room number doesn't exist");
                }
                else
                {
                    //lakuka proses penghapusan
                    repository.Remove(room);
                    await repository.SaveChangesAsync();
                }
            }
            catch (Exception Ex)
            {
                throw new Exception(Ex.InnerException.ToString());
            }
        }


    }
}
