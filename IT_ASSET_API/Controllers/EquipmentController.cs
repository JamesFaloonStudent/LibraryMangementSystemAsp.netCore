using jf_assigment_1.Services;
using jf_assigment_1.Database;
using jf_assigment_1.Models;
using jf_assigment_1.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_ASSET_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EquipmentController(LibraryMangementDbContext dbContext, IEquimentRepostiory equipmentRepostiory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAvailable()
    {
        var equipment = await dbContext.Equipment
            .Where(e => e.IsAvailable)
            .OrderBy(e => e.AssetTag)
            .ToListAsync();

        return Ok(equipment);
    }


    [HttpGet]
    public async Task<IActionResult> Update(Equipment request)
    {
        try
        {
            equipmentRepostiory.UpdateEquiment(request);
            return Ok(Request);

        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the equipment.", details = ex.Message });
        }



    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "A valid equipment id is required." });
        }

        Equipment? equipment = await dbContext.Equipment.FindAsync(id);
        if (equipment == null)
        {
            return NotFound(new { message = $"Equipment with id {id} not found." });
        }

        return Ok(equipment);
    }

    [HttpPost]
    [Route("create")]
    [Authorize(Roles = AppRoles.ITAdmin)]
    public async Task<IActionResult> Create([FromBody] Equipment request)
    {
        if (string.IsNullOrWhiteSpace(request.AssetTag) || string.IsNullOrWhiteSpace(request.DeviceName))
        {
            return BadRequest(new { message = "AssetTag and DeviceName are required." });
        }

        try
        {
            equipmentRepostiory.AddEquiment(request);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the equipment.", details = ex.Message });

        }

        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Equipment request)
    {
        if (string.IsNullOrWhiteSpace(request.AssetTag) || string.IsNullOrWhiteSpace(request.DeviceName))
        {
            return BadRequest(new { message = "AssetTag and DeviceName are required." });
        }

        Equipment? equipment = await dbContext.Equipment.FindAsync(id);
        if (equipment == null)
        {
            return NotFound(new { message = "Equipment not found." });
        }

        bool duplicateTag = await dbContext.Equipment.AnyAsync(e => e.Id != id && e.AssetTag == request.AssetTag);
        if (duplicateTag)
        {
            return Conflict(new { message = "AssetTag already exists." });
        }

        equipment.AssetTag = request.AssetTag.Trim();
        equipment.DeviceName = request.DeviceName.Trim();
        equipment.IsAvailable = request.IsAvailable;

        await dbContext.SaveChangesAsync();
        return Ok(equipment);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.ITAdmin)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            equipmentRepostiory.DeleteEquiment(id);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the equipment.", details = ex.Message });
        }
        return NoContent();
    }



    [HttpPatch("{id:int}")]
    [Authorize(Roles = AppRoles.ITAdmin)]
    public async Task<IActionResult> Patch(int id, Equipment equipment)
    {
        try
        {
            equipmentRepostiory.UpdateEquiment(equipment);

        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the equipment.", details = ex.Message });

        }
        
        return Ok(equipment);
    }
}
