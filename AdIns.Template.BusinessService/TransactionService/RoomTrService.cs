using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RoomTrService : BaseService, IRoomTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public RoomTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRoomTrObService iRoomTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoom(ReqAddRoomObj req)
        {
            if(req.MaxCapacity > 4)
            {
                throw new AdInsCustomException(ExceptionConstant.MAXIMUM_REACH,
                    new[] { "Room capacity is over" });
            }

            
        }

        public Task EditRoom(ReqEditRoomObj req)
        {
            throw new NotImplementedException();
        }

        public Task DeleteRoom(ReqDeleteRoomObj req)
        {
            throw new NotImplementedException();
        }
    }
}
