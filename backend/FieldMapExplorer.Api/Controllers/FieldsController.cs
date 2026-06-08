using FieldMapExplorer.Api.DTOs;
using FieldMapExplorer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FieldMapExplorer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FieldsController(IFieldService fieldService, ILogger<FieldsController> logger) : ControllerBase
{
    /// <summary>
    /// Returns agricultural fields optionally filtered by search text, crop type, status, or bounding box.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FieldDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetFields([FromQuery] FieldQueryDto query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Validate that either all bbox params are present or none
        var bboxParams = new[] { query.MinLat, query.MinLng, query.MaxLat, query.MaxLng };
        if (bboxParams.Any(p => p.HasValue) && !bboxParams.All(p => p.HasValue))
        {
            return BadRequest(new { error = "Provide all four bounding box parameters (minLat, minLng, maxLat, maxLng) or none." });
        }

        logger.LogInformation("GET /api/fields called");
        var fields = await fieldService.GetFieldsAsync(query);
        return Ok(fields);
    }
}
