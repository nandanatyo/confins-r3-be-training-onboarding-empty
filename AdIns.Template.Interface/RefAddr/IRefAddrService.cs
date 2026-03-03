using AdIns.Template.DTO.Request.ref_addr;
using AdIns.Template.DTO.Response.ref_addr;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.Service
{
    public interface IRefAddrService
    {

        Task AddAsync(ReqAddRefAddr request);
    }
}