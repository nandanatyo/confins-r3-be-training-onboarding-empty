using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
        public RoomTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomByRoomId(ReqByIdObj request)
        {
            Room room = await context.Room
                .Where(x => x.RoomId == request.Id)
                .FirstOrDefaultAsync();

            if(room == null)
            {
                return null;
            }

            return room;
        }

        public async Task<Room> GetRoomByRoomNumber(ReqByNumberObj request)
        {
            Room room = await context.Room
                .Where(x => x.RoomNumber == request.Number)
                .FirstOrDefaultAsync();

            if(room == null)
            {
                return null;
            }

            return room;
        }
    }
}
