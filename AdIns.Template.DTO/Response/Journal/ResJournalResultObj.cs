using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Prototype.DTO.Response.Journal
{
    public class ResJournalResultObj: BaseResponseObj
    {
        public ResJournalResultObj() : base()
        {
        }

        public string Result { get; set; }
    }
}
