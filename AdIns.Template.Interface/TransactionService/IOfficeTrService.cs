using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeTrService
    {
        Task<Office> AddOffice(ReqAddOfficeObj req);
        Task<Office> UpdOffice(ReqUpdOfficeObj req);
    }
}
