using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Product
{
	public class ReqDeleteProductObj: BaseRequestObj
    {
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product code cannot be empty."),
            StringLength(20, ErrorMessage = "Product code cannot be more than {1}.")]
        public string ProductCode { get; set; }
    }
}

