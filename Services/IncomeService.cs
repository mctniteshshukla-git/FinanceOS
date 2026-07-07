using Finance.Api.Data;
using Finance.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Services
{
    public class IncomeService : IIncomeService
    {
        private readonly FinanceDbContext _context;

        public IncomeService(FinanceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Income>> GetAllAsync()
        {
            return await _context.Incomes
                .Include(i => i.Account)
                .Include(i => i.IncomeCategory)
                .ToListAsync();
        }

        public async Task<Income?> GetByIdAsync(int id)
        {
            return await _context.Incomes
                .Include(i => i.Account)
                .Include(i => i.IncomeCategory)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Income> CreateAsync(Income income)
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == income.AccountId);

            if (account == null)
                throw new Exception("Account not found.");

            _context.Incomes.Add(income);

            account.CurrentBalance += income.Amount;

            await _context.SaveChangesAsync();

            return income;
        }

        public async Task<bool> UpdateAsync(int id, Income income)
        {
            var existingIncome = await _context.Incomes.FindAsync(id);

            if (existingIncome == null)
                return false;

            existingIncome.Title = income.Title;
            existingIncome.Amount = income.Amount;
            existingIncome.IncomeDate = income.IncomeDate;
            existingIncome.Notes = income.Notes;
            existingIncome.AccountId = income.AccountId;
            existingIncome.IncomeCategoryId = income.IncomeCategoryId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var income = await _context.Incomes.FindAsync(id);

            if (income == null)
                return false;

            _context.Incomes.Remove(income);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}