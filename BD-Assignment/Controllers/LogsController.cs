using BD_Assignment.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BD_Assignment.Controllers
{
    [ApiController]
    [Route("api/logs")]
    public class LogsController : ControllerBase
    {
        private readonly ICountryRepository _repository;

        public LogsController(ICountryRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("blocked-attempts")]
        public IActionResult GetLogs(int page = 1, int pageSize = 10)
        {
            var logs = _repository.GetLogs()
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            return Ok(logs);
        }
    }
}

