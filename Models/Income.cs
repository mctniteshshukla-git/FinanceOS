using System.ComponentModel.DataAnnotations;

namespace Finance.Api.Models
{
    public class Income
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime IncomeDate { get; set; }

        public string? Notes { get; set; }

        // Relationships
        public int AccountId { get; set; }
        public Account? Account { get; set; }

        public int IncomeCategoryId { get; set; }
        public IncomeCategory? IncomeCategory { get; set; }
    }
}
