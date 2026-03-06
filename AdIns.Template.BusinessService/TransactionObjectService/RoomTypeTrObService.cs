using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.roomtype;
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
    public class RoomTypeTrObService : BaseService, IRoomTypeTrObService
    {
        private readonly TemplateContext context;

        public RoomTypeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResListRoomTypeObj> GetAllRoomTypes()
        {
            ResListRoomTypeObj res = new ResListRoomTypeObj();

            res.ListRoomTypeObj = (from rt in context.RoomType
                               select new ResRoomTypeObj
                               {
                                   RoomTypeId = rt.RoomTypeId,
                                   RoomTypeCode = rt.RoomTypeCode,
                                   RoomTypeName = rt.RoomTypeName,
                                   IsActive = rt.IsActive
                               }).ToList();
            return res;
        }

        public async Task<RoomType> GetRoomTypeByRoomTypeId (ReqByIdObj req)
        {
            RoomType roomType = await context.RoomType.Where(x => x.RoomTypeId == req.id).FirstOrDefaultAsync();
            return roomType;
        }
    }
}
