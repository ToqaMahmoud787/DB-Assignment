using BD_Assignment.Models;
using System.Collections.Concurrent;

namespace BD_Assignment.Repositories
{


    public class CountryRepository : ICountryRepository
    {
        private readonly ConcurrentDictionary<string, string> _blockedCountries = new();
        private readonly ConcurrentDictionary<string, DateTime> _temporaryBlocks = new();
        private readonly ConcurrentBag<BlockAttemptLog> _logs = new();

        public bool AddBlockedCountry(string code)
        {
            return _blockedCountries.TryAdd(code.ToUpper(), code.ToUpper());
        }

        public bool RemoveBlockedCountry(string code)
        {
            return _blockedCountries.TryRemove(code.ToUpper(), out _);
        }

        public IEnumerable<string> GetBlockedCountries(string? search = null)
        {
            var countries = _blockedCountries.Keys
                .Concat(_temporaryBlocks.Keys)
                .Distinct();

            if (!string.IsNullOrWhiteSpace(search))
            {
                countries = countries.Where(c =>
                    c.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return countries;
        }

        public bool AddTemporaryBlock(string code, DateTime expiry)
        {
            return _temporaryBlocks.TryAdd(code.ToUpper(), expiry);
        }

        public bool IsCountryBlocked(string code)
        {
            return _blockedCountries.ContainsKey(code.ToUpper()) ||
                   (_temporaryBlocks.TryGetValue(code.ToUpper(), out var expiry) && expiry > DateTime.UtcNow);
        }

        public void AddLog(BlockAttemptLog log)
        {
            _logs.Add(log);
        }

        public IEnumerable<BlockAttemptLog> GetLogs()
        {
            return _logs.OrderByDescending(x => x.Timestamp);
        }

        public void RemoveExpiredTemporaryBlocks()
        {
            var expired = _temporaryBlocks
                .Where(x => x.Value <= DateTime.UtcNow)
                .Select(x => x.Key)
                .ToList();

            foreach (var key in expired)
            {
                _temporaryBlocks.TryRemove(key, out _);
            }
        }
    }
}

