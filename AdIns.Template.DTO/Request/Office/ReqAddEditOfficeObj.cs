using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Employee;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddEditOfficeObj: BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(13, ErrorMessage = "Office Code cannot be longer than 13 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Code cannot be empty")]
        public long OfficeCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Office Name cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Name cannot be empty")]
        public string OfficeName { get; set; }

        [Required(ErrorMessage = "Main Branch indicator is required")]
        public bool MainBranch { get; set; }

        [DataType(DataType.Text)]
        public string OfficeParentName { get; set; }
        [AllowNull]
        public long? OfficeParentId { get; set; }

        [DataType(DataType.Text)] 
        [StringLength(200, ErrorMessage = "Office Address cannot be longer than 200 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Address cannot be empty")]
        public string OfficeAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Office Phone Number cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Office Phone Number cannot be empty")]
        public string OfficePhoneNumber { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zipcode cannot be longer than 10 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zipcode cannot be empty")]
        public string Zipcode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be longer than 50 characters.")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan cannot be longer than 50 characters.")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kota cannot be longer than 50 characters.")]
        public string Kota { get; set; }

        public List<ReqEmployeeObj> ListEmployee {  get; set; }
    }
}
