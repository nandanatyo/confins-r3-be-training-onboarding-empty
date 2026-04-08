using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OfficeBankAcc
{
    public class ResOfficeBankAccObj : BaseResponseObj
    {
        public long OfficeBankAccId { get; set; }
        public long RefOfficeId { get; set; }
        public string? OfficeBankAccCode { get; set; }
        public string? OfficeBankAccBranch { get; set; }
        public string? OfficeBankAccName { get; set; }
        public string? OfficeBankAccNo { get; set; }
        public long RefBankId { get; set; }
        public long RefCurrId { get; set; }
        public string MrBankAccPurpose { get; set; }
        public long RefMasterId { get; set; }
        public decimal EndBalAmt { get; set; }
        public string BankAccType { get; set; }
    }
}
