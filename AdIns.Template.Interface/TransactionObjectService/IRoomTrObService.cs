using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomByRoomId (ReqByIdObj req);
        Task<Room> GetRoomByRoomNumber (ReqByNumberObj req); 
    }
}
