using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Common
{
    public static class CommonConstant
    {
        public const bool DEFAULT_ACTIVE_NEW_USER = true;
        public const bool DEFAULT_ACTIVE_NEW_ROLE = true;
        public const bool DEFAULT_ACTIVE_WORKING_HOUR_SCHM = true;
        public const bool DEFAULT_HOLIDAY_SCHM = true;

        public const string INVALID_REQUEST = "Invalid request";
        public const string DATA_NOT_FOUND = "Data not found";

        public const string LOAN_PREFIX = "LN";
        public const string LOAN_SEQUENCE_NAME = "LOAN";
        public const int DAILY_FINE_AMOUNT = 5000;
    }
}
