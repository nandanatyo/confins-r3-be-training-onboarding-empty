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
        public const string SEND_HOTEL_DATA_ROUTE_KEY = "Queue:Queues:SendHotelData_Jocelyn:RouteKey";
        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
        public const string INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA = "INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA";
        public const string INTEGRATION_MAPPING_CODE_TEST_DIRECT_API = "INTEGRATION_MAPPING_CODE_TEST_DIRECT_API";
        public const string CONNECTION_STRING_INTEGRATION = "ConnectionStrings:INTEGRATION:URL";
    }
}
