using BD_Assignment.Models;

namespace BD_Assignment.Services
{
    
    public class IpLookupService : IIpLookupService
    {
        private readonly HttpClient _httpClient;

        public IpLookupService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CountryInfoResponse?> LookupIpAsync(string ip)
        {
            var response = await _httpClient.GetFromJsonAsync<IpApiResponse>($"https://ipapi.co/{ip}/json/");
            

            if (response == null) return null;

            return new CountryInfoResponse
            {
                CountryCode = response.country_code,
                CountryName = response.country_name,
                ISP = response.org
            };
        }

        private class IpApiResponse
        {
            public string country_code { get; set; }
            public string country_name { get; set; }
            public string org { get; set; }
        }
    }
}

