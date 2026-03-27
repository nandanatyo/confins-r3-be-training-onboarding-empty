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
        public const string SEND_ADD_EMPLOYEE_ATTENDANCE_DATA_EXCHANGE_NAME = "Queue:Queues:AddAttendance_HardianRaffaell:ExchangeName";
        public const string SEND_ADD_EMPLOYEE_ATTENDANCE_DATA_ROUTE_KEY = "Queue:Queues:AddAttendance_HardianRaffaell:RouteKey";
        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
        public const string INTEGRATION_MAPPING_CODE_SEND_EMPLOYEE_ATTENDANCE_DATA = "ADD_ATTENDANCE_EXAM_2026_HARDIAN";
        public const string INACTIVE_EMPLOYEE = "Inactive";
        public const string UNASSIGNED_EMPLOYEE = "Unassigned";
        public const string ASSIGNED_EMPLOYEE = "Assigned";
    }
}
