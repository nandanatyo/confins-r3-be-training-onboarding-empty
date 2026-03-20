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

        // GENERAL
        public const string DATA_NOT_FOUND = "DATA_NOT_FOUND";
        public const string INVALID_INPUT = "INVALID_INPUT";

        // DUPLICATE
        public const string DUPL_BOOK = "DUPL_BOOK";
        public const string DUPL_LOAN_NO = "DUPL_LOAN_NO";

        // BOOK
        public const string BOOK_STOCK_EMPTY = "BOOK_STOCK_EMPTY";
        public const string BOOK_STILL_USED = "BOOK_STILL_USED";
        public const string INVALID_PUBLISH_DATE = "INVALID_PUBLISH_DATE";

        // LOAN
        public const string INVALID_LOAN_DATE = "INVALID_LOAN_DATE";
        public const string LOAN_DETAIL_EMPTY = "LOAN_DETAIL_EMPTY";
    }
}
