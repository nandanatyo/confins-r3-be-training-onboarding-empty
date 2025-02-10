using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Service.QueryService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Payment;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class PaymentTrService : BaseService, IPaymentTrService
    {
        private readonly TemplateContext context;
        private IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;

        public PaymentTrService(TemplateContext context, IRoomTrObService iRoomTrObService, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ReservationPayment(ReqPaymentObj request)
        {
            List<Room> roomList = new List<Room>();

            Reservation reservation = await context.Reservation.Where(Q => Q.ReservationId == request.ReservationId).FirstOrDefaultAsync();
            if (reservation == null)
            {
                string[] err = { "Reservation " + request.ReservationId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            Room room = await context.Room.Where(Q => Q.RoomId == reservation.RoomId).FirstOrDefaultAsync();
            if (room.RoomStat == CommonConstant.ROOM_NOT_AVAILABLE)
            {
                throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
            }

            if (request.PaymentAmt < reservation.TotalPrice || request.PaymentAmt > reservation.TotalPrice)
            {
                string[] err = { "Payment Amount" };
                throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
            }

            roomList.Add(room);

            if (room.ConnectedRoomId != null)
            {
                Room connectedRoom = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
                {
                    Id = (long)room.ConnectedRoomId,
                });
                roomList.Add(connectedRoom);
            }

            Payment newPayment = new Payment
            {
                ReservationId = request.ReservationId,
                PaymentDt = request.PaymentDt,
                PaymentAmt = request.PaymentAmt,
                PaymentMethod = request.PaymentMethod
            };

            roomList.ForEach(x => x.RoomStat = CommonConstant.ROOM_NOT_AVAILABLE);

            await repository.AddAsync(newPayment);
            await repository.SaveChangesAsync();
        }
    }
}
