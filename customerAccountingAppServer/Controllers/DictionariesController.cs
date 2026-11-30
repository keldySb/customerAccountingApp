using customerAccountingAppServer.Classes;
using customerAccountingAppServer.Classes.databaseTables;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace customerAccountingAppServer.Controllers
{
    [ApiController]
    [Route("api/dictionaries")]
    public class DictionariesController : ControllerBase
    {
        private readonly DataBaseConnection _connection;

        public DictionariesController(DataBaseConnection connection)
        {
            _connection = connection;
        }

        [HttpGet("statuses")]
        public async Task<ActionResult<List<DictionaryItems>>> GetStatus([FromQuery] bool changeStatus = false)
        {
            List<DictionaryItems> tableData = new List<DictionaryItems>();

            await using (NpgsqlConnection con = _connection.getConnection())
            {
                await con.OpenAsync();

                string sql = "SELECT id, name FROM statuses";

                if (changeStatus)
                {
                    sql += " WHERE name IN ('Направлено в УК', 'Выполнено')"; 
                }

                sql += " ORDER BY id";

                await using(NpgsqlCommand command = new NpgsqlCommand(sql, con))
                {
                    await using (NpgsqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            tableData.Add(new DictionaryItems(
                                reader.GetInt32(0),
                                reader[1].ToString()));
                        }
                    }
                    return Ok(tableData);
                }
            }
        }

        private async Task<List<DictionaryItems>> GetBody(string sql)
        {
            List<DictionaryItems> tableData = new List<DictionaryItems>();

            await using (NpgsqlConnection con = _connection.getConnection())
            {
                await con.OpenAsync();

                await using (NpgsqlCommand command = new NpgsqlCommand(sql, con))
                {
                    await using (NpgsqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            tableData.Add(new DictionaryItems(
                                reader.GetInt32(0),
                                reader[1].ToString()));
                        }
                    }
                    return tableData;
                }
            }
        }


        [HttpGet("priorities")]
        public async Task<ActionResult<List<DictionaryItems>>> GetPriority()
        {
            return Ok(await GetBody("SELECT id, name FROM priorities"));
        }

        [HttpGet("managers")]
        public async Task<ActionResult<List<DictionaryItems>>> GetManager()
        {
            return Ok(await GetBody("SELECT d.id ," +
                                    " CONCAT_WS(' ', d.last_name, d.first_name, d.middle_name) AS name" +
                                    " FROM dispatchers d"));
        }

        [HttpGet("reasons")]
        public async Task<ActionResult<List<DictionaryItems>>> GetReason()
        {
            return Ok(await GetBody("SELECT id, name FROM reasons"));
        }

        [HttpGet("categories")]
        public async Task<ActionResult<List<DictionaryItems>>> GetCategory([FromQuery] int? reason)
        {
            List<DictionaryItems> tableData = new List<DictionaryItems>();

            await using (NpgsqlConnection con = _connection.getConnection())
            {
                await con.OpenAsync();

                await using (NpgsqlCommand command = new NpgsqlCommand("SELECT ct.id, ct.name FROM categories ct" +
                                                                                " LEFT JOIN reasons r ON ct.reason_id = r.id" +
                                                                                " WHERE r.id = @reason", con))
                {
                    if (reason != null)
                        command.Parameters.AddWithValue("@reason", (object?)reason ?? DBNull.Value);
                    await using (NpgsqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            tableData.Add(new DictionaryItems(
                                reader.GetInt32(0),
                                reader[1].ToString()));
                        }
                    }
                    return Ok(tableData);
                }
            }
        }
    }
}
