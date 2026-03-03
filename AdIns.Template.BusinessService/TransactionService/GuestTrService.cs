using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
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
    public class GuestTrService : BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public GuestTrService(TemplateContext context, IHttpContextAccessor httpContextAccessor, Func<BaseDbContext, IRepository> repository) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        // GANTI SEMUA JADI GUEST
        //[Decorate(typeof(TransactionHandler))]
        //public async Task AddEditGuest(ReqAddEditGuestObj request)
        //{
        //    ReqByCodeObj reqByCode = new ReqByCodeObj()
        //    {
        //        Code = request.full
        //    };

        //    Room currRoom = await iRoomTrObService.GetRoomByRoomNumber(reqByCode);


        //    if (currRoom == null)
        //    {
        //        Room newRoom = new Room()
        //        {
        //            RoomNumber = request.RoomNumber,
        //            RoomStat = request.RoomStat,
        //            PricePerNight = request.PricePerNight,
        //            MaxCapacity = request.MaxCapacity,
        //        };

        //        await repository.AddAsync(newRoom);
        //    }


        //    else
        //    {
        //        // UPDATE
        //        currRoom.RoomNumber = request.RoomNumber;
        //        currRoom.RoomStat = request.RoomStat;
        //        currRoom.PricePerNight = request.PricePerNight;
        //        currRoom.MaxCapacity = request.MaxCapacity;
        //    }


        //    await repository.SaveChangesAsync();
        //}
    }
}
