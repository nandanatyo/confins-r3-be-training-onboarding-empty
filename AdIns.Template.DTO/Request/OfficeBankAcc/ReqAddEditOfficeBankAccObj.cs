using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.OfficeBankAcc
{
    public class ReqAddEditOfficeBankAccObj : BaseRequestObj
    {
        public long? OfficeBankAccId { get; set; }

        [Required(ErrorMessage = "Office cannot be empty")]
        public long RefOfficeId { get; set; }

        [Required(ErrorMessage = "Bank cannot be empty")]
        public long RefBankId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Account Code cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Account Code cannot be empty")]
        public string OfficeBankAccCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Branch cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Branch cannot be empty")]
        public string OfficeBankAccBranch { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string OfficeBankAccName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Account Number cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Account Number cannot be empty")]
        public string OfficeBankAccNo { get; set; }

        [Required(ErrorMessage = "Currency cannot be empty")]
        public long RefCurrId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Account Type cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Branch cannot be empty")]
        public string BankAccType { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Account Purpose cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Account Purpose cannot be empty")]
        public string MrBankAccPurpose { get; set; }
    }
}
