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
        public const string ADD_ATTENDANCE_EXCHANGE_NAME = "Queue:Queues:AddAttendance_Kelvin:ExchangeName";
        public const string ADD_ATTENDANCE_ROUTE_KEY = "Queue:Queues:AddAttendance_Kelvin:RouteKey";
        public const string INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE = "ADD_ATTENDANCE_EXAM_2026_KELVINLIHANDY";
        public const string DELETE_ATTENDANCE_EXCHANGE_NAME = "Queue:Queues:DeleteAttendance_Kelvin:ExchangeName";
        public const string DELETE_ATTENDANCE_ROUTE_KEY = "Queue:Queues:DeleteAttendance_Kelvin:RouteKey";
        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
    }
}
