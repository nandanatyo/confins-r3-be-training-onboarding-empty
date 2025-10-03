using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResGetCustAndWishlistDataByCustName : BaseResponseObj
    {
        [AllowNull]
        public long CustId { get; set; }
        public string CustFullName { get; set; }
        public DateTime Dob { get; set; }
        public string BankAccountNo { get; set; }
        public string BankName { get; set; }
        public string BankBranch { get; set; }
        public string IdNo { get; set; }
        public string Gender { get; set; }
        public Boolean IsMarried { get; set; }
        public long RefIdentityTypeId { get; set; }
        public List<WishListObj> ListWishlist { get; set; }
    }
}
