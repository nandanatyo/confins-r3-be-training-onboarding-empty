using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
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
        public RoomTypeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResRoomTypeByIdObj> GetAllRoomType()
        {
            ResRoomTypeByIdObj res = new ResRoomTypeByIdObj();
            res.ListRoomTypeByIdObj = (
                from lr in context.RoomTypes
                select new ResRoomTypeObj
                {
                    RoomTypeId = lr.RoomTypeId,
                    RoomTypeCode = lr.RoomTypeCode,
                    RoomTypeName = lr.RoomTypeName,
                    IsActive = lr.IsActive
                }).ToList();

            return res;

        }
    }
}
