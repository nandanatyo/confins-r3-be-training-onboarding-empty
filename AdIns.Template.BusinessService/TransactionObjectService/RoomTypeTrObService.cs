using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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

        public RoomTypeTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResListRoomTypeObj> GetAllRoomTypes()
        {
            ResListRoomTypeObj res = new ResListRoomTypeObj();

            res.ListRoomTypeObj = (from r in context.RoomType
                                               select new RoomTypeObj
                                               {
                                                   RoomTypeId = r.RoomTypeId,
                                                   RoomTypeName = r.RoomTypeName,
                                                   IsActive = r.IsActive,
                                               }).ToList();

            return res;
        }



    }
}
