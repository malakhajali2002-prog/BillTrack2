using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace BillTrack2.Presentation.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public ActionResult Get()
    {
        try
        {
            return Ok(Enumerable.Range(1, 5).Select(index => new WeatherForecast // error200 برجع اذا في بيانات
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray());
        }
        catch (Exception ex)
        {
            return StatusCode(500, JsonSerializer.Serialize(new[]
            {
                new
                {
                    Code = 20150,
                    Details = ex.Message
                }
            }));
        }
    }
}