using AdIns.Template.DTO.Response.CustomObj;

using AdIns.DataModel.Base;

using System;

using System.Collections.Generic;

using System.ComponentModel.DataAnnotations.Schema;

using System.ComponentModel.DataAnnotations;

using System.Linq;

using System.Text;

using System.Threading.Tasks;
 
namespace AdIns.Template.DTO.Response.CustomObj

{

    public class RefAddrObj

    {

        public long RefAddrId { get; set; }

        public string RefAddrCode { get; set; }

        public string RefAddrName { get; set; }

    }

}

