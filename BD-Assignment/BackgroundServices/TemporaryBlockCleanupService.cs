using BD_Assignment.Repositories;

namespace BD_Assignment.BackgroundServices
{
    public class TemporaryBlockCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public TemporaryBlockCleanupService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();

                var repo = scope.ServiceProvider.GetRequiredService<ICountryRepository>();
                repo.RemoveExpiredTemporaryBlocks();

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    
}
}
