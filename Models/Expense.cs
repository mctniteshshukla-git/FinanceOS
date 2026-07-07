using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finance.Api.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }

        public string? Notes { get; set; }

        // Foreign Keys

        public int AccountId { get; set; }

        public int ExpenseCategoryId { get; set; }

        // Navigation Properties

        public Account? Account { get; set; }

        public ExpenseCategory? ExpenseCategory { get; set; }
    }
}