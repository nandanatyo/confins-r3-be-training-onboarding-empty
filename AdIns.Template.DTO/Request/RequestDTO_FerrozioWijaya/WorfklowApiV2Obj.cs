using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RequestDTO_FerrozioWijaya
{
    public class WorkflowApiV2Obj
    {

        public string Id
        {
            get;
            set;
        }

        public string WFCode
        {
            get;
            set;
        }

        public Dictionary<string, string> ListValue
        {
            get;
            set;
        }
    }
}
