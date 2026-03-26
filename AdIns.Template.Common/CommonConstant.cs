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

        // Master Sequence
        public const string EMPLOYEE_PREFIX = "EMP";
        public const string EMPLOYEE_SEQUENCE_NAME = "EMPLOYEE_SEQ";
        public const string OFFICE_PREFIX = "OFF";
        public const string OFFICE_SEQUENCE_NAME = "OFFICE_SEQ";

        // Employee status
        public const string ACTIVE = "Active";
        public const string INACTIVE = "Inactive";

        // Assigned Status
        public const string ASSIGNED = "Assigned";
        public const string UNASSIGNED = "Unassigned";

        // Employee contract
        public const string CONTRACT_INTERN = "Intern";
        public const string CONTRACT_TETAP = "Tetap";
        public const string CONTRACT_KONTRAK = "Kontrak";

        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
        public const string SEND_ADD_ATTENDANCE_DATA_ROUTE_KEY = "Queue:Queues:AddAttendance_Jasonsw:RouteKey";
        public const string SEND_ADD_ATTENDANCE_DATA_EXCHANGE_NAME = "Queue:Queues:AddAttendance_Jasonsw:ExchangeName";
        public const string INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA = "INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE_JASON";
    }
}

