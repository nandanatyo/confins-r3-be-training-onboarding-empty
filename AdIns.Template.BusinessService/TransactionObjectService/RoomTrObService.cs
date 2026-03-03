using AdIns.Core.Service;
using AdIns.Journal.DataModel.GenericTransactionModel;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomByRoomCode(ReqByCodeObj req)
        {
            Room room = context.Room
                .Where(x => x.RoomNumber == req.Code)
                .FirstOrDefault();

            return room;
        }

        public Task<Room> GetRoomByRoomCode(AdIns.Template.DTO.Request.General.ReqByCodeObj req)
        {
            throw new System.NotImplementedException();
        }
    }
}