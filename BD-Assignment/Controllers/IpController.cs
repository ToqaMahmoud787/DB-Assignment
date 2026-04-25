using BD_Assignment.Models;
using BD_Assignment.Repositories;
using BD_Assignment.Services;
using Microsoft.AspNetCore.Mvc;

namespace BD_Assignment.Controllers
{

    [ApiController]
    [Route("api/ip")]
    public class IpController : ControllerBase
    {
        private readonly IIpLookupService _ipService;
        private readonly ICountryRepository _repository;

        public IpController(IIpLookupService ipService, ICountryRepository repository)
        {
            _ipService = ipService;
            _repository = repository;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] string ipAddress)
        {
            var result = await _ipService.LookupIpAsync(ipAddress);
            return Ok(result);
        }

        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var country = await _ipService.LookupIpAsync(ip);

            bool blocked = _repository.IsCountryBlocked(country.CountryCode);

            _repository.AddLog(new BlockAttemptLog
            {
                IPAddress = ip,
                CountryCode = country.CountryCode,
                IsBlocked = blocked,
                Timestamp = DateTime.UtcNow,
                UserAgent = Request.Headers["User-Agent"]
            });

            return Ok(new
            {
                isBlocked = blocked,
                country = country.CountryCode
            });
        }
    }

}
