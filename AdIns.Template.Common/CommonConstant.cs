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

        // Room Constants
        public const int MAX_CAPACITY = 4;
        public const int MAX_CONNECTED_ROOMS = 2;
        public const string ROOM_STATUS_AVAILABLE = "AV";
        public const string ROOM_STATUS_NOT_AVAILABLE = "NA";

        public const string SEND_CUST_DATA_EXCHANGE_NAME = "Queue:Queues:SendCustData:ExchangeName";
        public const string SEND_CUST_DATA_ROUTE_KEY = "Queue:Queues:SendCustData:RouteKey";
        public const string SEND_HOTEL_DATA_ROUTE_KEY = "Queue:Queues:SendHotelData_gilangfh:RouteKey";
        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
        public const string INTEGRATION_MAPPING_CODE_SEND_CUST_DATA = "HOUSEKEEPINGTASK_GILANGFH";
    }
}
