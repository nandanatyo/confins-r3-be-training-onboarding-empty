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
        public const string RULE_OBJ_RES_CUST_GENDER = "ResultCustGender";
        public const string RULE_OBJ_RES_CUST_FAMILY = "ResultCustFamily";
        public const string RULE_OBJ_RES_CUST_BCA = "ResultCustBca";
        public const string RULE_OBJ_RES_SELLING_RATE = "ResultSellingRate";
        public const string RULE_OBJ_RES_NEGATIVE_CUST = "ResultNegativeCustomer";
        public const string ORD_STAT_NEW = "NEW";
        public const string ORD_STAT_CAN = "CAN";
        public const string ORD_STAT_REJ = "REJ";
        public const string ORD_STAT_DLO = "DLO";
        public const string ORD_STAT_RFA = "RFA";
        public const string ORD_NOTES_NEW = "New Order";
        public const string ORD_NOTES_CAN_IDNO = "Order Canceled Due to Incorrect ID Number";
        public const string ORD_NOTES_CAN_STOCK = "Order Canceled Due to Insufficient Stock";
        public const string ORD_NOTES_REJ = "Order Rejected";
        public const string ORD_NOTES_DLO = "Delivery Ordered";
        public const string ORD_NOTES_RFA = "Ready for Approval";
        public const string USER_TASK_DONE = "User Task is Completed";
        public const string PROCESS_KEY_ORDER_MANAGEMENT = "OrderManagement";
        public const string PROCESS_KEY_CHECK_PRODUCT_STOCK = "CheckProductStock";
        public const string TASK_DEFINITION_KEY_APPROVE_SHIPPING = "ApproveShippingRequest";
        public const string SHIPPING_DONE = "DONE";
    }
}
