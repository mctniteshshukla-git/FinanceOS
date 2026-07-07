using Finance.Api.Data;
using Finance.Api.Enums;
using Finance.Api.Models;

namespace Finance.Api.Services;

public static class DatabaseSeeder
{
    public static void Seed(FinanceDbContext context)
    {
        // Seed Accounts
        if (!context.Accounts.Any())
        {
            context.Accounts.AddRange(
                new Account
                {
                    Name = "Salary Account",
                    Type = AccountType.Bank,
                    OpeningBalance = 0,
                    CurrentBalance = 0,
                    IsActive = true
                },
                new Account
                {
                    Name = "Cash Wallet",
                    Type = AccountType.Cash,
                    OpeningBalance = 0,
                    CurrentBalance = 0,
                    IsActive = true
                },
                new Account
                {
                    Name = "Credit Card",
                    Type = AccountType.CreditCard,
                    OpeningBalance = 0,
                    CurrentBalance = 0,
                    IsActive = true
                },
                new Account
                {
                    Name = "Emergency Fund",
                    Type = AccountType.Bank,
                    OpeningBalance = 0,
                    CurrentBalance = 0,
                    IsActive = true
                }
            );
        }

        // Seed Expense Categories
        if (!context.ExpenseCategories.Any())
        {
            context.ExpenseCategories.AddRange(
                new ExpenseCategory { Name = "Food" },
                new ExpenseCategory { Name = "Fuel" },
                new ExpenseCategory { Name = "Rent" },
                new ExpenseCategory { Name = "Shopping" },
                new ExpenseCategory { Name = "Medical" },
                new ExpenseCategory { Name = "Insurance" },
                new ExpenseCategory { Name = "Electricity" },
                new ExpenseCategory { Name = "Internet" },
                new ExpenseCategory { Name = "Mobile" },
                new ExpenseCategory { Name = "Education" },
                new ExpenseCategory { Name = "Travel" },
                new ExpenseCategory { Name = "Entertainment" },
                new ExpenseCategory { Name = "Investment" },
                new ExpenseCategory { Name = "EMI" },
                new ExpenseCategory { Name = "Miscellaneous" }
            );
        }

        // Seed Income Categories
        if (!context.IncomeCategories.Any())
        {
            context.IncomeCategories.AddRange(
                new IncomeCategory { Name = "Salary" },
                new IncomeCategory { Name = "Bonus" },
                new IncomeCategory { Name = "Interest" },
                new IncomeCategory { Name = "Freelancing" },
                new IncomeCategory { Name = "Business" },
                new IncomeCategory { Name = "Rental Income" },
                new IncomeCategory { Name = "Dividend" },
                new IncomeCategory { Name = "Refund" },
                new IncomeCategory { Name = "Gift" },
                new IncomeCategory { Name = "Other" }
            );
        }

        context.SaveChanges();
    }
}