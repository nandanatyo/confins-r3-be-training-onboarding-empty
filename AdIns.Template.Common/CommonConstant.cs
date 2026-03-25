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

       // Contract Status
        public const string CONTRACT_STATUS_INTERN = "Intern";
        public const string CONTRACT_STATUS_KONTRAK = "Kontrak";
        public const string CONTRACT_STATUS_TETAP = "Tetap";

        // Employee Status
        public const string EMPLOYEE_STATUS_ACTIVE = "Active";
        public const string EMPLOYEE_STATUS_INACTIVE = "Inactive";

        // Assigned Status
        public const string ASSIGNED_STATUS_UNASSIGNED = "Unassigned";
        public const string ASSIGNED_STATUS_ASSIGNED = "Assigned";
    }
}
