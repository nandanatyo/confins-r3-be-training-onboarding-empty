using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.GuestDocumentCheckLog;
using AdIns.Template.DTO.Request.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Azure;
using Decor;
using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestDocumentCheckLogTrService : BaseService, IGuestDocumentCheckLogTrService
    {
        private readonly IRepository repository;
        private readonly TemplateContext context;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestDocumentCheckLogTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor ContextAncessor, IGuestTrObService iGuestTrObService) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuestDocumentCheckLog(ReqGuestDocumentCheckLogObj request)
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

            GuestDocumentCheckLog newLog = new GuestDocumentCheckLog
            {
                GuestId = request.GuestId,
                DocumentType = "KTP",
                IsValid = request.IsValid,
            };

            await repository.AddAsync(newLog);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task CheckValidationAndAddGuestDocumentCheckLog(ReqGuestDocumentCheckLogObj request)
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

            bool isValid = request.IdNo.Length == 16;

            GuestDocumentCheckLog newLog = new GuestDocumentCheckLog
            {
                GuestId = request.GuestId,
                DocumentType = "KTP",
                IsValid = isValid,
            };

            await repository.AddAsync(newLog);
            await repository.SaveChangesAsync();
        }
    }
}
