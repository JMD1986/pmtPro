using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice.Api.Dtos;
using Practice.Api.Services;

namespace Practice.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolicyholdersController(IPolicyholderService policyholders) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PolicyholderDto>>> GetAll(CancellationToken cancellationToken)
    {
        var list = await policyholders.GetAllAsync(cancellationToken);
        return Ok(list);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PolicyholderDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var dto = await policyholders.GetByIdAsync(id, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<PolicyholderDto>> Create(
        [FromBody] CreatePolicyholderRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.PolicyNumber))
            return BadRequest("Name, Email, and PolicyNumber are required.");

        try
        {
            var created = await policyholders.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (DbUpdateException)
        {
            return Conflict("A policyholder with this email may already exist.");
        }
    }
}
