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
    public class RoomTypeTrObService : BaseService, IRoomTypeTrObService
    {
        private readonly TemplateContext context;

        public RoomTypeTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<RoomType> GetRoomTypeById(ReqByIdObj request)
        {
            RoomType roomType = await context.RoomType.Where(x => x.RoomTypeId == request.Id).FirstOrDefaultAsync();
            return roomType ?? null;
        }
    }
}
