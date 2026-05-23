using System;
namespace Exam23052026
{
    public class Expense
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        public decimal Amount { get; set; }

        public string Category { get; set; }

        public DateTime ExpenseDate { get; set; }

        public bool IsRequired { get; set; }
    }
}
