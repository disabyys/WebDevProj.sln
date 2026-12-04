using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebDevProj.Api.Models;
using WebDevProj.Api.Models.Dtos;
using WebDevProj.Api.Services;

namespace WebDevProj.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ValeraController : ControllerBase
{
    private readonly IValeraService _service;
    private readonly ICurrentUserService _currentUser;

    public ValeraController(
        IValeraService service,
        ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    // GET /api/valera - только Admin
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<ValeraResponse>>> GetAll()
    {
        var valeras = await _service.GetAllAsync();
        return Ok(valeras.Select(ValeraResponse.From));
    }

    // GET /api/valera/my - свои Валеры
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<ValeraResponse>>> GetMy()
    {
        var valeras = await _service.GetByUserIdAsync(_currentUser.GetUserId());
        return Ok(valeras.Select(ValeraResponse.From));
    }

    // GET /api/valera/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ValeraResponse>> GetById(int id)
    {
        var valera = await _service.GetByIdAsync(id);

        if (valera is null)
            return NotFound();

        if (!CanAccess(valera))
            return Forbid();

        return Ok(ValeraResponse.From(valera));
    }

    // POST /api/valera
    [HttpPost]
    public async Task<ActionResult<ValeraResponse>> Create(
        [FromBody] CreateValeraRequest request)
    {
        var valera = new Valera
        {
            Name = request.Name,
            Health = request.Health,
            Alcohol = request.Alcohol,
            Cheer = request.Cheer,
            Fatigue = request.Fatigue,
            Money = request.Money,
            UserId = _currentUser.GetUserId()
        };

        var created = await _service.CreateAsync(valera);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ValeraResponse.From(created));
    }

    // PUT /api/valera/1
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ValeraResponse>> Update(
        int id,
        [FromBody] UpdateValeraRequest request)
    {
        var existing = await _service.GetByIdAsync(id);

        if (existing is null)
            return NotFound();

        if (!CanAccess(existing))
            return Forbid();

        var valera = new Valera
        {
            Name = request.Name,
            Health = request.Health,
            Alcohol = request.Alcohol,
            Cheer = request.Cheer,
            Fatigue = request.Fatigue,
            Money = request.Money
        };

        var updated = await _service.UpdateAsync(id, valera);

        return Ok(ValeraResponse.From(updated!));
    }

    // DELETE /api/valera/1
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _service.GetByIdAsync(id);

        if (existing is null)
            return NotFound();

        if (!CanAccess(existing))
            return Forbid();

        await _service.DeleteAsync(id);

        return NoContent();
    }

    // POST /api/valera/1/actions/work
    [HttpPost("{id:int}/actions/{actionName}")]
    public async Task<ActionResult<ValeraResponse>> PerformAction(
        int id,
        string actionName)
    {
        var valera = await _service.GetByIdAsync(id);

        if (valera is null)
            return NotFound();

        if (!CanAccess(valera))
            return Forbid();

        try
        {
            switch (actionName.ToLowerInvariant())
            {
                case "work": valera.GoToWork(); break;
                case "nature": valera.EnjoyNature(); break;
                case "wine": valera.DrinkVineWatchTv(); break;
                case "bar": valera.GoToBar(); break;
                case "marginals": valera.DrinkWithMarginals(); break;
                case "sleep": valera.Sleep(); break;
                case "sing": valera.SingInSubway(); break;
                default: return BadRequest($"Unknown action: {actionName}");
            }
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        await _service.UpdateAsync(id, valera);

        return Ok(ValeraResponse.From(valera));
    }

    private bool CanAccess(Valera valera)
    {
        return _currentUser.IsAdmin()
            || valera.UserId == _currentUser.GetUserId();
    }
}
