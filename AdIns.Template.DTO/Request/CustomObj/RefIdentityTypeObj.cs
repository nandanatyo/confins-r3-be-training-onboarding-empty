using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class RefIdentityTypeObj
    {
        public string IdentityTypeCode { get; set; }
        public string IdentityTypeName { get; set; }
    }
}
