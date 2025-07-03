using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddEditCustObj : BaseRequestObj
    {
        [AllowNull]
        public string CUSTFULLNAME { get; set; }
        public DateTime DOB { get; set; }
        public string BANKNAME { get; set; }
        public string BANKBRANCH { get; set; }
        public string BANKACCOUNTNO { get; set; }
        public string IDNO { get; set; }
        public string GENDER { get; set; }
        public Boolean ISMARRIED { get; set; }
        public long REFIDENTITYTYPEID { get; set; }
    }
}
