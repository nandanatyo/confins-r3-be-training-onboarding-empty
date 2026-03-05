using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomServiceTrObService : BaseService, IRoomServiceTrObService
    {
        private readonly TemplateContext context;
        public RoomServiceTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RoomService> GetRoomServiceById(ReqByIdObj req)
        {
            RoomService roomService = await context.RoomService.Where(x => x.ServiceId == req.Id)
                .FirstOrDefaultAsync();
            return roomService;
        }

        public Task<RoomService> GetRoomServiceById(DTO.Request.General.ReqByIdObj req)
        {
            throw new NotImplementedException();
        }
    }
}
