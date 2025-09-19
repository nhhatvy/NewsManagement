using BusinessObjects.Models;

namespace Services
{
    public interface ISystemAccountService
    {
        Task<IEnumerable<SystemAccount>> GetAll();
        Task AddAccount(SystemAccount account);
        Task UpdateAccount(SystemAccount account);
        Task<SystemAccount> GetAccountByEmailAndPassword(string email, string password);
        Task<SystemAccount> GetAccountById(int idAccount);
        Task<string> GetNextAccountIdAsync();
        Task<SystemAccount> GetAccountByEmail(string email);
        Task DeleteAccount(SystemAccount account);
    }
}
