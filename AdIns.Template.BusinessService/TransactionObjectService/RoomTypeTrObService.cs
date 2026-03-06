using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.Room;
using AdIns.Template.DTO.Responses.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTypeTrObService : BaseService, IRoomTypeTrObService
    {
        private readonly TemplateContext context;
        public RoomTypeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResRoomTypeListObj> GetAllRoomTypes()
        {
            ResRoomTypeListObj res = new ResRoomTypeListObj();
            res.ListRoomType = (from c in context.RoomType
                            select new ResRoomTypeObj
                            {
                                RoomTypeCode = c.RoomTypeCode,
                                RoomTypeId = c.RoomTypeId,
                                RoomTypeName = c.RoomTypeName,
                                IsActive = c.IsActive
                            }).ToList();
            return res;
        }

        public async Task<RoomType> GetRoomTypeById(ReqByIdObj req)
        {

            RoomType roomType = await context.RoomType.Where(x => x.RoomTypeId == req.Id)
                .FirstOrDefaultAsync();
            return roomType;
        }

    }
}
