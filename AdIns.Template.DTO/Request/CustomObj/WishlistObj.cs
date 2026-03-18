using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class WishlistObj
    {
        [Required(ErrorMessage = "CustId cannot be empty")]
        [AllowNull]
        public long CustId { get; set; }

        [Required(ErrorMessage = "ProductId cannot be empty")]
        [AllowNull]
        public long ProductId { get; set; }
    }
}
