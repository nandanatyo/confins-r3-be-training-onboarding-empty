using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomById(DTO.General.ReqByIdObj request)
        {
            Room room = await context.Room.Where(x => x.RoomId == request.Id).FirstOrDefaultAsync();
            return room ?? null;
        }

        public async Task<Room> GetRoomByRoomNumber(DTO.General.ReqByNumberObj request)
        {
            Room room = await context.Room.Where(x => x.RoomNumber == request.Number).AsNoTracking().FirstOrDefaultAsync();
            return room ?? null;
        }

        public async Task<List<Room>> GetRoomListById(ReqByIdObj request)
        {
            List<Room> rooms = await context.Room.Where(x => x.RoomId == request.Id).AsNoTracking().ToListAsync();
            return rooms ?? new List<Room>();
        }
    }
}
