using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomType;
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
    public class RoomTypeTrObService :  BaseService, IRoomTypeTrObService
    {
        private readonly TemplateContext context;
        public RoomTypeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<ResListRoomTypeObj> GetAllRoomType()
        {
            ResListRoomTypeObj res = new ResListRoomTypeObj();

            res.RoomTypeList = await context.RoomType
                .Select(x => new ResRoomTypeObj
                {
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeCode = x.RoomTypeCode,
                    RoomTypeName = x.RoomTypeName,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return res;
        }

        public async Task<ResRoomTypeObj> GetRoomTypeById(ReqByIdObj req)
        {
            ResRoomTypeObj data = await context.RoomType
                .Where(x => x.RoomTypeId == req.id)
                .Select(x => new ResRoomTypeObj
                {
                    RoomTypeId = x.RoomTypeId,
                    RoomTypeCode = x.RoomTypeCode,
                    RoomTypeName = x.RoomTypeName,
                    IsActive = x.IsActive
                })
                .FirstOrDefaultAsync();

            if (data == null)
                throw new Exception("Room Type not found");

            return data;
        }
    }
}
