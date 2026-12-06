using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

[Route("api/prtest")]
public class PrTestController : Controller
{
    private readonly SqlConnection _db;

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string name)
    {
        var command = new SqlCommand("SELECT Id, Name FROM Products WHERE Name = '" + name + "'", _db);
        return Ok(command.ExecuteReader());
    }
}
