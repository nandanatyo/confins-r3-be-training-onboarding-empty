using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Category;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Wishlist
{
    public class ReqAddWishlistObj : BaseRequestObj
    {
        public List<ReqProductIdCustIdObj> ReqProductIdCustIdObjs { get; set; }
    }
}
