using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefAddr;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefAddrTrObjService
    {
        Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj request);
        Task<RefAddr> GetRefAddrByName(ReqByNameObj request);
        Task<ResRefAddrListObj> GetAllRefAddr();
    }
}
