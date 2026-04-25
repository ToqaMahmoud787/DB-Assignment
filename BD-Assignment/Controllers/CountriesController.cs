using BD_Assignment.Models;
using BD_Assignment.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BD_Assignment.Controllers
{
    [ApiController]
    [Route("api/countries")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryRepository _repository;

        public CountriesController(ICountryRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("block")]
        public IActionResult BlockCountry(BlockCountryRequest request)
        {
            var added = _repository.AddBlockedCountry(request.CountryCode);

            if (!added)
                return Conflict("Country already blocked");

            return Ok("Country blocked successfully");
        }
        [HttpGet("blocked")]
        public IActionResult GetBlockedCountries(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null)
        {
            var countries = _repository.GetBlockedCountries(search);

            var totalCount = countries.Count();

            var pagedCountries = countries
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Data = pagedCountries
            });
        }

        [HttpDelete("block/{countryCode}")]
        public IActionResult UnblockCountry(string countryCode)
        {
            var removed = _repository.RemoveBlockedCountry(countryCode);

            if (!removed)
                return NotFound("Country not found");

            return Ok("Country unblocked");
        }

        [HttpPost("temporal-block")]
        public IActionResult TemporaryBlock(TemporaryBlockRequest request)
        {
            if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
                return BadRequest("Duration must be between 1 and 1440");

            var added = _repository.AddTemporaryBlock(
                request.CountryCode,
                DateTime.UtcNow.AddMinutes(request.DurationMinutes));

            if (!added)
                return Conflict("Country already temporarily blocked");

            return Ok("Country temporarily blocked");
        }
    }

}
