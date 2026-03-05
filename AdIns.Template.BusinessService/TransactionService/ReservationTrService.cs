using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Foundation.DTO.Response.RefJobTitle;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.reservation;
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
    public class ReservationTrService : BaseService, IReservationTrService
{
        private TemplateContext context;
        private IRepository repository;
        private readonly IReservationTrObService iReservationTrObService;

        public ReservationTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
        Func<BaseDbContext, IRepository> repository, IReservationTrObService iReservationTrObService)
        : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iReservationTrObService = iReservationTrObService;
        }

      //  [Decorate(typeof(TransactionHandler))]
       // public async Task<Reservation> AddEditReservationAndListRoomService(ReqAddEditReservationAndListRoomServiceObj req);
         //   ReqByCod
    }
}
