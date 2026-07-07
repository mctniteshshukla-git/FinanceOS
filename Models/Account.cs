using Finance.Api.Enums;

namespace Finance.Api.Models
{
    public class Account
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public AccountType Type { get; set; }

        public decimal OpeningBalance { get; set; }

        public decimal CurrentBalance { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Income> Incomes { get; set; }
            = new List<Income>();

        public ICollection<Expense> Expenses { get; set; }
            = new List<Expense>();
    }
}