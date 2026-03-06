using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
    public class RoomTypeTrObService : BaseService, IRoomTypeTrObService
    {
        TemplateContext context;

        public RoomTypeTrObService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;            
        }

        public async Task<ResRoomTypeListObj> GetAllRoomTypes()
        {
            ResRoomTypeListObj res = new ResRoomTypeListObj()
            {
                ListRoomTypeObj = (from rt in context.RoomType
                               select new ResRoomTypeObj
                               {
                                   RoomTypeId = rt.RoomTypeId,
                                   RoomTypeCode = rt.RoomTypeCode,
                                   RoomTypeName = rt.RoomTypeName,
                                   IsActive = rt.IsActive,
                               }).ToList()
            };
            return res;
        }

        public async Task<ResRoomTypeObj> GetRoomTypeById(ReqByIdObj request)
        {
            RoomType rt = await context.RoomType.Where(x => x.RoomTypeId == request.Id)
                .AsNoTracking().FirstOrDefaultAsync();

            if (rt == null) return null;

            ResRoomTypeObj res = new()
            {
                RoomTypeId = rt.RoomTypeId,
                RoomTypeCode = rt.RoomTypeCode,
                RoomTypeName = rt.RoomTypeName,
                IsActive = rt.IsActive,
            };
            return res;
        }
    }
}
