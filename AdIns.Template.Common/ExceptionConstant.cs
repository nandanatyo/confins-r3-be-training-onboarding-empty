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

        public const string LOAN_NOT_FOUND = "Loan not found";
        public const string LOAN_ALREADY_RETURNED = "Loan already returned";
        public const string INVALID_LOAN_DATE = "Loan date cannot be greater than due date";
        public const string LOANS_NOT_FOUND = "Loans not found";

        public const string BOOK_NOT_FOUND = "Book not found";
        public const string BOOK_ALREADY_EXISTS = "Book with the same title and author already exists";
        public const string BOOK_STOCK_NOT_AVAILABLE = "Stock not available for book";
        public const string STOCK_INVALID = "Stock must be greater than 0";
        public const string INVALID_PUBLISH_DATE = "Publish date cannot be greater than today";
        public const string BOOKS_NOT_FOUND = "Books not found";
        public const string BOOK_IN_USE = "Book is used in loan and cannot be deleted";
    }
}
