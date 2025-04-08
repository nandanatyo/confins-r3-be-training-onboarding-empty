using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Service.QueryService;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RoomType;
using AdIns.Template.DTO.Response.RoomType;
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
    public class RoomTypeTrService : BaseService, IRoomTypeTrService
    {
        private readonly IRepository repository;
        private readonly TemplateContext context;

        public RoomTypeTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRoomType(ReqRoomTypeObj request)
        {

            RoomType newRoom = new RoomType
            {
                RoomTypeName = request.RoomTypeName,
                IsActive = request.IsActive
            };

            await repository.AddAsync(newRoom);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddTestingRoomType(ReqRoomTypeObj request)
        {
            RoomType newRoom = new RoomType
            {
                RoomTypeName = request.RoomTypeName,
                IsActive = request.IsActive,
            };
            await repository.AddAsync(newRoom);
            await repository.SaveChangesAsync();
        }
    }
}
