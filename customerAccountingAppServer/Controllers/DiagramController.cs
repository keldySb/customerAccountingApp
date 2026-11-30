using customerAccountingAppServer.Classes;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace customerAccountingAppServer.Controllers
{
    [ApiController]
    [Route("api/count")]
    public class DiagramController : ControllerBase
    {
        private readonly DataBaseConnection _connection;

        public DiagramController(DataBaseConnection connection)
        {
            _connection = connection;
        }


        [HttpGet("statuses")]
        public async Task<ActionResult<List<DiagramClass>>> GetCountRequests([FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string? reason, [FromQuery] string? category)
        {
            List<DiagramClass> diagram = new List<DiagramClass>();

            await using (NpgsqlConnection con = _connection.getConnection())
            {
                string request = "";

                string dateFilter = "";

                if (dateFrom.HasValue)
                    dateFilter += " AND c.created_time >= @date_from";

                if (dateTo.HasValue)
                    dateFilter += " AND c.created_time < @date_to + INTERVAL '1 day'";

                if (string.IsNullOrEmpty(reason) && string.IsNullOrEmpty(category))
                {
                    request = "SELECT count(*), s.name FROM clients_requests c" +
                                      " LEFT JOIN statuses s ON c.status_id = s.id" +
                                      " WHERE c.status_id = s.id" +
                                      dateFilter +
                                      " GROUP BY s.name";
                }
                else if (reason != null && string.IsNullOrEmpty(category))
                {
                    request = "SELECT count(*), s.name  FROM clients_requests c" +
                                        " LEFT JOIN statuses s ON c.status_id = s.id" +
                                        " LEFT JOIN categories ct ON c.category_id = ct.id" +
                                        " LEFT JOIN reasons r ON ct.reason_id = r.id" +
                                        " WHERE r.name = @reason" +
                                        dateFilter +
                                        " GROUP BY s.name";
                }
                else if (reason != null && category != null)
                {
                    request = "SELECT count(*), s.name  FROM clients_requests c" +
                                    " LEFT JOIN statuses s ON c.status_id = s.id" +
                                    " LEFT JOIN categories ct ON c.category_id = ct.id" +
                                    " WHERE ct.name = @category" +
                                    dateFilter +
                                    " GROUP BY s.name";
                }

                await con.OpenAsync();

                await using(NpgsqlCommand command = new NpgsqlCommand(request, con))
                {
                    if (reason != null && string.IsNullOrEmpty(category))
                        command.Parameters.AddWithValue("@reason", reason);
                    if (reason != null && category != null)
                        command.Parameters.AddWithValue("@category", category);

                    command.Parameters.AddWithValue("@date_from", (object?)dateFrom ?? DBNull.Value);
                    command.Parameters.AddWithValue("@date_to", (object?)dateTo ?? DBNull.Value);
                    await using (NpgsqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            diagram.Add(new DiagramClass
                            {
                                Count = reader.GetInt32(0),
                                Name = reader[1].ToString()
                            });
                        }
                    }
                    return Ok(diagram);
                }
            }
        }
        
        [HttpGet("priorities")]
        public async Task<ActionResult<List<DiagramClass>>> GetCountPriorities([FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, [FromQuery] string? reason, [FromQuery] string? category)
        {
            List<DiagramClass> diagram = new List<DiagramClass>();

            await using (NpgsqlConnection con = _connection.getConnection())
            {
                string request = "";

                string dateFilter = "";

                if (dateFrom.HasValue)
                    dateFilter += " AND c.created_time >= @date_from";

                if (dateTo.HasValue)
                    dateFilter += " AND c.created_time < @date_to + INTERVAL '1 day'";

                if (string.IsNullOrEmpty(reason) && string.IsNullOrEmpty(category))
                {                                         
                    request = "SELECT count(*), COALESCE(p.name, 'Не указан') AS name  FROM clients_requests c" +
                                    " LEFT JOIN priorities p ON c.priority_id = p.id" +
                                    " WHERE 1=1" + dateFilter +
                                    " GROUP BY COALESCE(p.name, 'Не указан')";
                }
                else if (reason != null && string.IsNullOrEmpty(category))
                {
                    request = "SELECT count(*), COALESCE(p.name, 'Не указан') AS name  FROM clients_requests c" +
                                        " LEFT JOIN priorities p ON c.priority_id = p.id" +
                                        " LEFT JOIN categories ct ON c.category_id = ct.id" +
                                        " LEFT JOIN reasons r ON ct.reason_id = r.id" +
                                        " WHERE r.name = @reason" + dateFilter +
                                        " GROUP BY COALESCE(p.name, 'Не указан')";
                } else if (reason != null && category != null)
                {
                    request = "SELECT count(*), COALESCE(p.name, 'Не указан') AS name  FROM clients_requests c" +
                                    " LEFT JOIN priorities p ON c.priority_id = p.id" +
                                    " LEFT JOIN categories ct ON c.category_id = ct.id" +
                                    " WHERE ct.name = @category" + dateFilter +
                                    " GROUP BY COALESCE(p.name, 'Не указан')";
                }

                await con.OpenAsync();

                await using (NpgsqlCommand command = new NpgsqlCommand(request, con))
                {
                    if (reason != null && string.IsNullOrEmpty(category))
                        command.Parameters.AddWithValue("@reason", reason);
                    if (reason != null && category != null)
                        command.Parameters.AddWithValue("@category", category);

                    command.Parameters.AddWithValue("@date_from", (object?)dateFrom ?? DBNull.Value);
                    command.Parameters.AddWithValue("@date_to", (object?)dateTo ?? DBNull.Value);
                    await using (NpgsqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            diagram.Add(new DiagramClass
                            {
                                Count = reader.GetInt32(0),
                                Name = reader[1].ToString()
                            });
                        }
                    }
                    return Ok(diagram);
                }
            }
        }
    }

}
