using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqEditProductObj : BaseRequestObj
    {

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product name cannot be empty."),
            StringLength(100, ErrorMessage = "Product name cannot be more than {1}.")]
        public string ProductName { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product code cannot be empty."),
            StringLength(20, ErrorMessage = "Product code cannot be more than {1}.")]
        public string ProductCode { get; set; }
    }
}