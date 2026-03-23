using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Reference;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefZipcodeTrObService
    {
        // Balikin detail Kelurahan, Kecamatan, Kota berdasarkan Zipcode
        Task<ResZipcodeDetailObj> GetZipcodeById(ReqByIdObj req);
    }
}
