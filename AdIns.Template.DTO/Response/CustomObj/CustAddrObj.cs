using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ResCustAddrObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public long CustId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public long RefAddrId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public string Address { get; set; }
    }
}
