using BD_Assignment.Models;

namespace BD_Assignment.Repositories
{
    public interface ICountryRepository
    {

        bool AddBlockedCountry(string code);
        bool RemoveBlockedCountry(string code);
        IEnumerable<string> GetBlockedCountries(string? search = null);

        bool AddTemporaryBlock(string code, DateTime expiry);
        bool IsCountryBlocked(string code);

        void AddLog(BlockAttemptLog log);
        IEnumerable<BlockAttemptLog> GetLogs();

        void RemoveExpiredTemporaryBlocks();
    }
}
