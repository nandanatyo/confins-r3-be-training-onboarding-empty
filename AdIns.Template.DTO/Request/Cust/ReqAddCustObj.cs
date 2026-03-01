//using AdIns.DataModel.Base;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Diagnostics.CodeAnalysis;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AdIns.Template.DTO.Request.Cust
//{
//    public class ReqAddCustObj : BaseRequestObj
//    {
//        [DataType(DataType.Text)]
//        [StringLength(100, ErrorMessage = "Name cannot be more than {1} characters")]
//        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
//        public string CustFullName { get; set; }
//        public DateTime Dob { get; set; }
//        public string IdNo { get; set; }
//        public string Gender { get; set; }
//        public bool IsMarried { get; set; }
//        public string BankName { get; set; }
//        public string BankBranch { get; set; }
//        public string BankAccountNo { get; set; }

//        public long RefIdentityTypeId { get; set; }
//    }
//}
