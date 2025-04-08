using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.GuestDocumentCheckLog;
using AdIns.Template.DTO.Request.GuestRejection;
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
    public class GuestRejectionTrService : BaseService, IGuestRejectionTrService
    {
        private readonly IRepository repository;
        private readonly TemplateContext context;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestRejectionTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor ContextAncessor, IGuestTrObService iGuestTrObService) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuestRejection(ReqGuestRejectionObj request)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.GuestId
            };

            Guest isExist = await iGuestTrObService.GetGuestById(reqById);

            if (isExist == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new string[] { "Id " + reqById.Id });
            }

            GuestRejection newRejection = new GuestRejection
            {
                GuestId = request.GuestId,
                RejectReason = request.RejectReason,
            };

            await repository.AddAsync(newRejection);
            await repository.SaveChangesAsync();
        }
    }
}
