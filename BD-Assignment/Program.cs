using BD_Assignment.BackgroundServices;
using BD_Assignment.Repositories;
using BD_Assignment.Services;

namespace BD_Assignment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

           builder.Services.AddSingleton<ICountryRepository, CountryRepository>();
            builder.Services.AddHttpClient<IIpLookupService, IpLookupService>();

            builder.Services.AddHostedService<TemporaryBlockCleanupService>();

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.MapControllers();

            app.Run();
        }
    }
}