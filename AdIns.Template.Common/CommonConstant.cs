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

        public const string EMPLOYEE_STATUS_ACTIVE = "Active";
        public const string EMPLOYEE_STATUS_INACTIVE = "Inactive";

        public const string EMPLOYEE_CONTRACT_INTERN = "Intern";

        public const string ASSIGNED_STATUS_ASSIGNED = "Assigned";
        public const string ASSIGNED_STATUS_UNASSIGNED = "Unassigned";

        public const string OFFICE_SEQ_PREFIX = "OFF";
        public const string OFFICE_SEQ_NAME = "Office Code";
        public const string EMPLOYEE_SEQ_PREFIX = "EMP";
        public const string EMPLOYEE_SEQ_NAME = "Employee Code";

        public const bool OFFICE_ACTIVE = true;

        // Integration
        public const string ADD_ATTENDANCE_EXCHANGE_NAME = "Queue:Queues:AddAttendance_RichardChrysander:ExchangeName";
        public const string ADD_ATTENDANCE_ROUTE_KEY = "Queue:Queues:AddAttendance_RichardChrysander:RouteKey";
        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
        public const string INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE = "ADD_ATTENDANCE_EXAM_2026_RICHARDCHRYSANDER";


    }
}
