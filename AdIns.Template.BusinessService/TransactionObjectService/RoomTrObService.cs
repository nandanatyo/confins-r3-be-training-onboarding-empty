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

        public RoomTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<RoomType> GetRoomTypeByCode(ReqByCodeObj req)
        {
            RoomType roomType = context.RoomType.Where(x => x.RoomTypeCode == req.code).FirstOrDefaultAsync().Result;
            return roomType;
        }
        
        public async Task<Room> GetRoomById(ReqByIdObj req)
        {
            Room room = context.Room.Where(x => x.RoomId == req.id).FirstOrDefaultAsync().Result;
            return room;
        }
        
        public async Task<Room> GetRoomByNo(ReqByCodeObj req)
        {
            Room room = context.Room.Where(x => x.RoomNumber == req.code).FirstOrDefaultAsync().Result;
            return room;
        }
    }
}
