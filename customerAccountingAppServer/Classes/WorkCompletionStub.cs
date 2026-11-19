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

                    await using var transaction = await con.BeginTransactionAsync();

                    string updateSql = """
                        UPDATE clients_requests
                        SET status_id = 5,
                            work_comment = 'Работы выполнены',
                            closed_time = COALESCE(closed_time, CURRENT_TIMESTAMP)
                        WHERE status_id = 4
                          AND uk_decision = 2
                          AND COALESCE(work_comment, '') = ''
                        RETURNING id
                        """;

                    List<int> requestIds = new List<int>();

                    await using (NpgsqlCommand updateCommand = new NpgsqlCommand(updateSql, con, transaction))
                    await using (NpgsqlDataReader reader = await updateCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            requestIds.Add(reader.GetInt32(0));
                        }
                    }

                    foreach (int requestId in requestIds)
                    {
                        string commentSql = """
                            INSERT INTO request_comments
                                (request_id, author_side, comment_type, comment,
                                 status_before, status_after)
                            VALUES
                                (@request_id, 'TSS', 'work', 'Работы выполнены', 4, 5)
                            """;

                        await using NpgsqlCommand commentCommand =
                            new NpgsqlCommand(commentSql, con, transaction);

                        commentCommand.Parameters.AddWithValue("@request_id", requestId);

                        await commentCommand.ExecuteNonQueryAsync();
                    }

                    await transaction.CommitAsync();
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
