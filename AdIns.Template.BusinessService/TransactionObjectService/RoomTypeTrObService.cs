using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTypeTrObService : IRoomTypeTrObService
    {
        private readonly TemplateContext context;

        public RoomTypeTrObService(TemplateContext context)
        {
            this.context = context;
        }

        public async Task<List<ResRoomTypeObj>> GetAllRoomType()
        {
            return await context.RoomType
                .Select(rt => new ResRoomTypeObj
                {
                    RoomTypeId = rt.RoomTypeId,
                    RoomTypeCode = rt.RoomTypeCode,
                    RoomTypeName = rt.RoomTypeName,
                    IsActive = rt.IsActive
                })
                .AsNoTracking()
                .ToListAsync();
        }
    }
}