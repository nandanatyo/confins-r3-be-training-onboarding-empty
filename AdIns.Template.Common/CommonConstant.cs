using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Common
{
    public static class CommonConstant
    {
        public const string SEND_HOTEL_DATA_DHITAN_EXCHANGE_NAME =
            "Queue:Queues:SendHotelData_Dhitan:ExchangeName";
        public const string SEND_HOTEL_DATA_DHITAN_ROUTE_KEY =
            "Queue:Queues:SendHotelData_Dhitan:RouteKey";
        public const string SYSTEM_FROM_AIT =
            "AIT_TRAINING";
        public const string INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA = "HOUSEKEEPINGTASK_DHITAN";
        public const bool DEFAULT_ACTIVE_NEW_USER = true;
        public const bool DEFAULT_ACTIVE_NEW_ROLE = true;
        public const bool DEFAULT_ACTIVE_WORKING_HOUR_SCHM = true;
        public const bool DEFAULT_HOLIDAY_SCHM = true;
    }
}
