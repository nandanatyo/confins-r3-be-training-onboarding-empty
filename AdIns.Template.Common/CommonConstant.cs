using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Common
{
    public static class CommonConstant
    {
        public const string INTEGRATION_MAPPING_CODE_ADD_SHIPPING = "INTEGRATION_MAPPING_CODE_ADD_SHIPPING";
        public const string SEND_CUST_DATA_EXCHANGE_NAME = "Queue:Queues:SendCustData:ExchangeName";
        public const string SEND_ORDER_DATA_ROUTE_KEY = "Queue:Queues:SendOrderData:RouteKey";
        public const string SEND_CUST_DATA_ROUTE_KEY = "Queue:Queues:SendCustData:RouteKey";
        public const string SYSTEM_FROM_AIT = "AIT_TRAINING";
        public const string INTEGRATION_MAPPING_CODE_SEND_CUST_DATA = "INTEGRATION_MAPPING_CODE_SEND_CUST_DATA";
        public const string INTEGRATION_MAPPING_CODE_TEST_DIRECT_API = "INTEGRATION_MAPPING_CODE_TEST_DIRECT_API";
        public const string CONNECTION_STRING_INTEGRATION = "ConnectionStrings:INTEGRATION:URL";
        public const string CONNECTION_STRING_TOKEN = "ConnectionStrings:Workflow:APIKey";
        public const string API_PATH_API_HANDLER = "v1/Api/Integration/APIHandler";

        public const bool DEFAULT_ACTIVE_NEW_USER = true;
        public const bool DEFAULT_ACTIVE_NEW_ROLE = true;
        public const bool DEFAULT_ACTIVE_WORKING_HOUR_SCHM = true;
        public const bool DEFAULT_HOLIDAY_SCHM = true;
        public const string RULE_OBJ_CUSTOMER = "Customer";
        public const string RULE_OBJ_RES_CUST_GENDER = "ResultCustGender";
        public const string RULE_OBJ_RES_CUST_FAMILY = "ResultCustFamily";
        public const string RULE_OBJ_RES_CUST_BCA = "ResultCustBca";
        public const string RULE_OBJ_RES_SELLING_RATE = "ResultSellingRate";
        public const string RULE_OBJ_RES_NEGATIVE_CUST = "ResultNegativeCustomer";
        public const string RULE_OBJ_RES_CUST_DISCOUNT = "ResultCustDiscount";
        public const string ORD_STAT_NEW = "NEW";
        public const string ORD_STAT_CANCELED = "CAN";
        public const string ORD_STAT_REJECTED = "REJ";
        public const string ORD_STAT_ORDER_DELIVERED = "DLO";
        public const string ORD_STAT_READY_FOR_APPROVAL = "RFA";
        public const string ORD_NOTES_NEW = "New Order";
        public const string ORD_NOTES_CANCELED_IDNO = "Order Canceled Due to Incorrect ID Number";
        public const string ORD_NOTES_CANCELED_STOCK = "Order Canceled Due to Insufficient Stock";
        public const string ORD_NOTES_REJECTED = "Order Rejected";
        public const string ORD_NOTES_ORDER_DELIVERED = "Delivery Ordered";
        public const string ORD_NOTES_READY_FOR_APPROVAL = "Ready for Approval";
        public const string USER_TASK_DONE = "User Task is Completed";
        public const string PROCESS_KEY_ORDER_MANAGEMENT = "OrderManagement";
        public const string PROCESS_KEY_CHECK_PRODUCT_STOCK = "CheckProductStock";
        public const string PROCESS_KEY_CUST_DISCOUNT_MANAGEMENT = "CustomerDiscountManagement";
        public const string PROCESS_KEY_ADD_REF_ADDR = "AddRefAddress";
        public const string PROCESS_KEY_CHECK_STOCK_PRODUCT = "CheckStockProduct";
        public const string PROCESS_KEY_UPDATE_PRODUCT_STOCK = "UpdateProductStock"; 
        public const string PROCESS_KEY_ADD_FOOD_AND_BEVERAGE_ORDER = "AddFoodandBeverageOrder"; //
        public const string TASK_DEFINITION_KEY_APPROVE_SHIPPING = "ApproveShippingRequest";
        public const string TASK_DEFINITION_KEY_UPDATE_STOCK = "UpdateStock"; 
        public const string SHIPPING_DONE = "DONE";
        public const string PROCESS_KEY = "TESTCAMUNDA312";
        public const string OFFICE_CODE = "HO";
        public const string ROLE_CODE = "ARK";
        public const string WF_ORDER_FOOD_DRINK = "Order Added";
    }
}
