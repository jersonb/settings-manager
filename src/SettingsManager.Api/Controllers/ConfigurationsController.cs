using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace SettingsManager.Api.Controllers;

[ApiController]
[ApiVersion(version: "1")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ConfigurationsController : ControllerBase
{
    [HttpGet]
    [MapToApiVersion(version: "1")]
    public IActionResult GetConfigurations()
    {
        return Ok("Configurations retrieved successfully.");
    }
}