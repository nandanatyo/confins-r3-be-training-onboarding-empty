using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(TemplateContext context)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomById(ReqByIdObj req)
        {
            return await context.Set<Room>()
                .Where(x => x.RoomId == req.id)
                .FirstOrDefaultAsync();
        }

        public async Task<Room> GetRoomByIdLong(long id)
        {
            return await context.Set<Room>()
                .Where(x => x.RoomId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> CountConnectedRoom(long? connectedRoomId)
        {
            return await context.Set<Room>()
                .Where(x => x.ConnectedRoomId == connectedRoomId)
                .CountAsync();
        }
    }
}
