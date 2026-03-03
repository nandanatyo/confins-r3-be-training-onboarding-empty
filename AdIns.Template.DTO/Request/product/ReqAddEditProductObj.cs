using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.product
{
    public class ReqAddEditProductObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Code can not be more that {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Code can not be empty")]
        public string ProductCode { get; set; }



        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name can not be more that {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name can not be empty")]
        public string ProductName { get; set; }


        [Required(ErrorMessage = "Price cannot be empty")]
        public decimal Price { get; set; }

        public int Stock {  get; set; }

        [Required(ErrorMessage = "Category can not be empty")]
        public long CategoryId { get; set; }
    }
}
