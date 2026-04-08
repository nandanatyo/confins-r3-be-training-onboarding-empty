using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OfficeBankAcc
{
    public class ResOfficeBankAccountTypeObj
    {
        public long OfficeBankAccId { get; set; }
        public string? OfficeBankAccName { get; set; }
        public string BankAccType { get; set; }
    }
}
