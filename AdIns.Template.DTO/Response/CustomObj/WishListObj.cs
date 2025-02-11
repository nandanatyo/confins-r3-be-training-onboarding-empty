using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class WishListObj
    {
        public long WishlistId { get; set; }
        public long CustId { get; set; }
        public long ProductId { get; set; }
    }
}
