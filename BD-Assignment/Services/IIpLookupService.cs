using BD_Assignment.Models;

namespace BD_Assignment.Services
{
    public interface IIpLookupService
    {
        Task<CountryInfoResponse?> LookupIpAsync(string ip);
    }
}

