using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Mish10_API.Models;

namespace Mish10_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BowlersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetBowlers()
        {
            var bowlers = new List<Bowler>();

            var connectionString = "Data Source=" + Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BowlingLeague.sqlite");

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var query = @"
                    SELECT b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName,
                           t.TeamName, b.BowlerAddress, b.BowlerCity, b.BowlerState,
                           b.BowlerZip, b.BowlerPhoneNumber
                    FROM Bowlers b
                    JOIN Teams t ON b.TeamID = t.TeamID
                    WHERE t.TeamName IN ('Marlins', 'Sharks')";

                using (var command = new SqliteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bowlers.Add(new Bowler
                        {
                            BowlerFirstName = reader["BowlerFirstName"].ToString(),
                            BowlerMiddleInit = reader["BowlerMiddleInit"].ToString(),
                            BowlerLastName = reader["BowlerLastName"].ToString(),
                            TeamName = reader["TeamName"].ToString(),
                            BowlerAddress = reader["BowlerAddress"].ToString(),
                            BowlerCity = reader["BowlerCity"].ToString(),
                            BowlerState = reader["BowlerState"].ToString(),
                            BowlerZip = reader["BowlerZip"].ToString(),
                            BowlerPhoneNumber = reader["BowlerPhoneNumber"].ToString()
                        });
                    }
                }
            }

            return Ok(bowlers);
        }
    }
}