using Finance.Api.Models;

namespace Finance.Api.Services
{
    public interface IIncomeService
    {
        Task<IEnumerable<Income>> GetAllAsync();

        Task<Income?> GetByIdAsync(int id);

        Task<Income> CreateAsync(Income income);

        Task<bool> UpdateAsync(int id, Income income);

        Task<bool> DeleteAsync(int id);
    }
}