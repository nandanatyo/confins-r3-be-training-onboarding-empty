using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.product
{
    public class ReqAddEditProductObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Code cannot be longer than 20 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Code cannot be empty")]
        public string ProductCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string ProductName { get; set; }
        public int Stock {  get; set; }
        public decimal Price { get; set; }
        public long CategoryId { get; set; }


    }
}
