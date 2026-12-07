
using Microsoft.AspNetCore.Mvc;
using PromoCatcher.Services;

namespace PromoCatcher.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly FilterService _filterService;

    public TagsController(FilterService filterService)
    {
        _filterService = filterService;
    }

    // CREATE FILTER
    [HttpPost("filters")]
    public IActionResult CreateFilter(string name, int userId)
    {
        var filter = _filterService.CreateFilter(name, userId);

        return Ok(filter);
    }

    // CREATE TAG
    [HttpPost("filters/{filterId}")]
    public IActionResult CreateTag(int filterId, string[] tag)
    {
        var tags = _filterService.CreateTag(tag, filterId);

        if (tags == null)
            return NotFound();

        return Ok(tags);
    }

    // READ FILTER
    [HttpGet("filters/{filterId}")]
    public IActionResult GetFilter(int filterId)
    {
        var filter = _filterService.GetFilterById(filterId);

        if (filter == null)
            return NotFound();

        return Ok(filter);
    }

    // READ TAGS
    [HttpGet("filters/{filterId}/tags")]
    public IActionResult GetTags(int filterId)
    {
        var tags = _filterService.GetTagsByFilterId(filterId);

        return Ok(tags);
    }

    // UPDATE FILTER
    [HttpPut("filters/{filterId}")]
    public IActionResult UpdateFilter(int filterId, string name)
    {
        var filter = _filterService.UpdateFilter(filterId, name);

        if (filter == null)
            return NotFound();

        return Ok(filter);
    }

    // UPDATE TAG
    [HttpPut("{tagId}")]
    public IActionResult UpdateTag(int tagId, string[] tag)
    {
        var tags = _filterService.UpdateTags(tagId, tag);

        if (tags == null)
            return NotFound();

        return Ok(tags);
    }

    // DELETE FILTER
    [HttpDelete("filters/{filterId}")]
    public IActionResult DeleteFilter(int filterId)
    {
        if (!_filterService.DeleteFilter(filterId))
            return NotFound();

        return NoContent();
    }

    // DELETE TAG
    [HttpDelete("{tagId}")]
    public IActionResult DeleteTag(int tagId)
    {
        if (!_filterService.DeleteTags(tagId))
            return NotFound();

        return NoContent();
    }

    // LIST FILTERS
    [HttpGet("filters")]
    public IActionResult ListFilters(int userId)
    {
        var filters = _filterService.ListFilters(userId);

        return Ok(filters);
    }
}
