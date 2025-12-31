using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace GlcmsSendNotification
{
    public class Worker : BackgroundService
    {
        SqlConnection? _conn;
        SqlCommand? _cmd;
        SqlDataAdapter? _adapter;
        private IConfiguration? Configuration;
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        public void CreateConnection()
        {
            _conn = new SqlConnection(Configuration.GetConnectionString("constring"));
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            CreateConnection();
            while (!stoppingToken.IsCancellationRequested)
            {

                _logger.LogInformation("Closing worker now");
                _logger.LogInformation("printing connection",_conn);
                                   
                await Task.Delay(5000, stoppingToken);
                
            }
        }
    }
}