using System.Collections.Generic;
namespace Exam23052026
{
    public class Data
    {
        public decimal MonthlyLimit { get; set; }
        public List<Expense> Expenses{ get; set; }= new List<Expense>();
    }
}
