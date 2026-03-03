using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Category
{
    public class ReqAddRefAddrObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address Code cannot be empty."),
            StringLength(20, ErrorMessage = "Name cannot be more than {1}.")]
        public string AddrCode { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address Name cannot be empty."),
            StringLength(100, ErrorMessage = "Name cannot be more than {1}.")]
        public string AddrName { get; set; }
    }
}

