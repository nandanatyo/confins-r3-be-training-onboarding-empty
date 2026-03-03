using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.RefAddr
{
    public class ResRefAddrObj : BaseResponseObj
    {
        public long RefAddrId { get; set; }
        public string AddrCode { get; set; }
        public string AddrName { get; set; }
    }
}

