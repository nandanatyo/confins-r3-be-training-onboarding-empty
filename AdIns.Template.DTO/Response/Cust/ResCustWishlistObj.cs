using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResCustWishlistObj : BaseResponseObj
    {
        public long CustId { get; set; }
        public string CustFullName { get; set; }
        public string Gender { get; set; }
        public string RefIdTypeName { get; set; }
        public List<string> Address { get; set; }
    }
}
