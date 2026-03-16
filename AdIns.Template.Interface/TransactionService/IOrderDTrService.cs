using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderDTrService
    {
        Task<OrderD>CreateOrderDetail(string productCode, string productName, int qty, string notes);
    }
}
