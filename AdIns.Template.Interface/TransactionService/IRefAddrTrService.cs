using AdIns.Template.DTO.Request.refaddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface IRefAddrTrService
    {
        Task AddRefAddr(ReqAddRefAddrObj request);
    }
}
