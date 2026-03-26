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

        public const bool OFFICE_ACTIVE = true;
        public const bool OFFICE_INACTIVE = false;

        public const string EMPLOYEE_ACTIVE = "Active";
        public const string EMPLOYEE_INACTIVE = "Inactive";

        public const string EMPLOYEE_ASSIGNED = "Assigned";
        public const string EMPLOYEED_UNASSIGNED = "Unassigned";

        public const string EMPLOYEE_INTERN = "INTERN";
        public const string EMPLOYEE_KONTRAK = "KONTRAK";
        public const string EMPLOYEE_TETAP = "TETAP";

        public const string SEND_ADD_ATTENDANCE_DATA_ROUTE_KEY = "Queue:Queues:AddAttendance_FelixStevanus:RouteKey";
        public const string INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA = "ADD_ATTENDANCE_EXAM_2026_FELIXSTEVANUS";
        public const string ADD_ATTENDANCE_EXCHANGE_NAME = "Queue:Queues:AddAttendance_FelixStevanus:ExchangeName";
        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
    }
}
