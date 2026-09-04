using Microsoft.AspNetCore.Mvc;
using server.Models;
using server.Services;

namespace server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserInvoiceConfigurationController : ControllerBase
{
    private readonly MasterService _masterService;

    public UserInvoiceConfigurationController(
        MasterService masterService)
    {
        _masterService = masterService;
    }

    // GET: api/UserInvoiceConfiguration/1
    [HttpGet("{userId:int}")]
    public ActionResult<List<InvoiceColumnConfiguration>> GetUserColumns(
        int userId)
    {
        var columns = _masterService.GetActiveUserColumns(userId);

        return Ok(columns);
    }

    [HttpPut("{userId:int}")]
    public ActionResult<List<InvoiceColumnConfiguration>> Update(
    int userId,
    [FromBody] List<InvoiceColumnConfiguration> columns)
    {
        // 1. Check whether user has an invoice assigned
        var userInvoice = _masterService.GetUserInvoices()
            .FirstOrDefault(x => x.user_id == userId);

        if (userInvoice == null)
        {
            return NotFound(new
            {
                message = "No invoice assigned."
            });
        }

        // 2. Validate column configuration
        if (columns == null || columns.Count == 0)
        {
            return BadRequest(new
            {
                message = "Column configuration is required."
            });
        }

        // 3. Update user's column configuration
        var result = _masterService.UpdateUserColumns(
            userId,
            columns);

        return Ok(result);
    }
}