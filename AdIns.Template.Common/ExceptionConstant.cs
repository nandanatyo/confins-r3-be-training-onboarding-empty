using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Common
{
    public static class ExceptionConstant
    {
        public const string DUPL_USER_NAME = "DUPL_USER_NAME";
        public const string DUPL_CODE = "DUPL_CODE";
        public const string ROOM_CONNECTION_LIMIT_EXCEEDED = "ROOM_CONNECTION_LIMIT_EXCEEDED";
        public const string DATA_NOT_FOUND = "DATA_NOT_FOUND";
        public const string INVALID_ROOM_STAT = "INVALID_ROOM_STAT";
        public const string INVALID_MAX_CAPACITY = "INVALID_MAX_CAPACITY";
        public const string DUPL_ID_NO = "DUPL_ID_NO";

        // Reservation Domain
        public const string RESERVATION_NOT_FOUND = "RESERVATION_NOT_FOUND";
        public const string ROOM_NOT_AVAILABLE = "ROOM_NOT_AVAILABLE";
        public const string ROOM_ALREADY_BOOKED = "ROOM_ALREADY_BOOKED";
        public const string INVALID_DATE = "INVALID_DATE";
        public const string TOTAL_PRICE_MISMATCH = "TOTAL_PRICE_MISMATCH";
        public const string RESERVATION_HAS_PAYMENT = "RESERVATION_HAS_PAYMENT";
        public const string RESERVATION_ALREADY_STARTED = "RESERVATION_ALREADY_STARTED";
        public const string INVALID_SERVICE_DATE = "INVALID_SERVICE_DATE";

        // Room Domain
        public const string ROOM_NOT_FOUND = "ROOM_NOT_FOUND";
        public const string ROOM_NUMBER_ALREADY_EXISTS = "ROOM_NUMBER_ALREADY_EXISTS";
        public const string MAX_CAPACITY_EXCEEDED = "MAX_CAPACITY_EXCEEDED";
        public const string INVALID_ROOM_STATUS = "INVALID_ROOM_STATUS";
        public const string ROOM_SELF_CONNECTION = "ROOM_SELF_CONNECTION";
        public const string CONNECTED_ROOM_NOT_FOUND = "CONNECTED_ROOM_NOT_FOUND";
        public const string ROOM_MAX_CONNECTION = "ROOM_MAX_CONNECTION";
        public const string ROOM_HAS_ACTIVE_RESERVATION = "ROOM_HAS_ACTIVE_RESERVATION";

        // Guest Domain
        public const string GUEST_NOT_FOUND = "GUEST_NOT_FOUND";
        public const string GUEST_HAS_ACTIVE_RESERVATION = "GUEST_HAS_ACTIVE_RESERVATION";
        public const string DUPLICATE_ID_NO = "DUPLICATE_ID_NO";
    }
}
