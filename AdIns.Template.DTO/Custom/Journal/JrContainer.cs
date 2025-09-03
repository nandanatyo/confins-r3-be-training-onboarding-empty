using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class JrContainer
    {
        public JrContainer(string trxEventCode, string jrTxnCode, string trxNo,
            DateTime trxDt, string officeCode,
            string reqUsername, Dictionary<string, object> objs, string journalNo,
            string agrmntNo = null, DateTime? trxPostingDate = null)
        {
            TrxEventCode = trxEventCode;
            JrTxnCode = jrTxnCode;
            TrxNo = trxNo;
            TrxDt = trxDt;
            ReqUsername = reqUsername;
            Objs = objs;
            JrNo = journalNo;
            AgrmntNo = agrmntNo;
            TrxPostingDate = trxPostingDate;
            OfficeCode = officeCode;
            IsProcessed = false;
        }

        public bool IsProcessed
        {
            get;
            private set;
        }

        public void SetProcessed()
        {
            IsProcessed = true;
        }
        public Dictionary<string, object> Objs
        {
            get;
            private set;
        }

        public string JrNo
        {
            get;
            private set;
        }

        public string JrTxnCode
        {
            get;
            private set;
        }

        public string TrxEventCode
        {
            get;
            private set;
        }

        public string TrxNo
        {
            get;
            private set;
        }

        public DateTime TrxDt
        {
            get;
            private set;
        }

        public string OfficeCode
        {
            get;
            private set;
        }

        public string ReqUsername
        {
            get;
            private set;
        }

        public string AgrmntNo
        {
            get;
            private set;
        }

        public DateTime? TrxPostingDate
        {
            get;
            private set;
        }
    }
}
