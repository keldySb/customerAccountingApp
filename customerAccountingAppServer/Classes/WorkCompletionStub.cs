using Npgsql;

namespace customerAccountingAppServer.Classes
{
    public class WorkCompletionStub : BackgroundService
    {
        private readonly DataBaseConnection _connection;

        public WorkCompletionStub(DataBaseConnection connection)
        {
            _connection = connection;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);

                    await using NpgsqlConnection con = _connection.getConnection();
                    await con.OpenAsync();

                    string sql = "UPDATE clients_requests " +
                                "SET status_id = 6, " +
                                    "closed_time = CURRENT_TIMESTAMP, " +
                                    "work_comment = 'Работы выполнены' " +
                                    "WHERE status_id = 4 " +
                                    "AND uk_decision = 2 " +
                                    "AND work_comment IS NULL";

                    await using NpgsqlCommand command = new NpgsqlCommand(sql, con);

                    await command.ExecuteNonQueryAsync();
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
