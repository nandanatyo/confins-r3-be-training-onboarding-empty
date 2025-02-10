using AdIns.Template.DTO.Request.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IPaymentTrService
    {
        Task ReservationPayment(ReqPaymentObj request);
    }
}
