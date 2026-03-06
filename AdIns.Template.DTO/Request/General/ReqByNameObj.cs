using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.General
{
    public class ReqByNameObj : BaseRequestObj
    {
        public object name;

        public string Name { get; set; }
    }
}