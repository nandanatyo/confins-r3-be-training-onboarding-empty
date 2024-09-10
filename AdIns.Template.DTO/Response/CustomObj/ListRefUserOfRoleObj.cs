using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ListRefUserOfRoleObj
    {
        public string UserName { get; set; }
        public List<ListRoleOfUserObj> ListRoleOfUser {  get; set; }
    }
}
