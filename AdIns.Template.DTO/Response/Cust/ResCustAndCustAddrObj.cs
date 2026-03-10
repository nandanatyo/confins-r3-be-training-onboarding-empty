using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.RefAttr;
using AdIns.Template.DTO.Response.CustAddr;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust

{

    public class ResCustAndCustAddrObj : BaseResponseObj

    {

        public long CustId { get; set; }

        public string CustFullName { get; set; }

        public DateTime Dob { get; set; }

        public string BankName { get; set; }

        public string BankBranch { get; set; }

        public string BankAccountNo { get; set; }

        public string IdNo { get; set; }

        public string Gender { get; set; }

        public Boolean IsMarried { get; set; }

        public long RefIdentityTypeId { get; set; }

        public string RefIdentityTypeName { get; set; }

        public List<ResCustAddrObj> CustAddrs { get; set; }

        public List<ResRefAddrObj> RefAddrs { get; set; }


    }

}

