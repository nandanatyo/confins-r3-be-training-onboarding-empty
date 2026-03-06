using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Response;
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

        public RoomTypeTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResListRoomTypeObj> GetAllActiveRoomTypes()
        {
            ResListRoomTypeObj resListRoomTypeObj = new ResListRoomTypeObj();
            resListRoomTypeObj.ListRoomTypes = await (from rt in context.RoomType where rt.IsActive
                                               select new ResRoomTypeObj
                                               {
                                                   RoomTypeId = rt.RoomTypeId,
                                                   RoomTypeCode = rt.RoomTypeCode,
                                                   RoomTypeName = rt.RoomTypeName
                                               })
                                               .AsNoTracking().ToListAsync();
            return resListRoomTypeObj;
        }

        public async Task<RoomType> GetRoomTypeById(ReqByIdObj request)
        {
            RoomType roomType = await context.RoomType.Where(x => x.RoomTypeId == request.Id).FirstOrDefaultAsync();
            return roomType ?? null;
        }
    }
}
