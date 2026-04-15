using IT_ASSET_API.Controllers;
using jf_assigment_1.Database;
using jf_assigment_1.Models;
using jf_assigment_1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Tests;

public class EquipmentControllerTests : IDisposable
{
    private readonly LibraryMangementDbContext _dbContext;
    private readonly EquipmentController _controller;

    public EquipmentControllerTests()
    {
        DbContextOptions<LibraryMangementDbContext> options = new DbContextOptionsBuilder<LibraryMangementDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new LibraryMangementDbContext(options);
        var repository = new EquipmentRepository(_dbContext);
        _controller = new EquipmentController(_dbContext, repository);
    }

    [Fact]
    public async Task GetById_ReturnsBadRequest_ForNonPositiveId()
    {
        IActionResult result = await _controller.GetById(0);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenEquipmentMissing()
    {
        IActionResult result = await _controller.GetById(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenEquipmentExists()
    {
        var equipment = new Equipment
        {
            AssetTag = "ASSET-1001",
            DeviceName = "Dell Latitude"
        };

        _dbContext.Equipment.Add(equipment);
        await _dbContext.SaveChangesAsync();

        IActionResult result = await _controller.GetById(equipment.Id);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
        Equipment payload = Assert.IsType<Equipment>(ok.Value);
        Assert.Equal(equipment.Id, payload.Id);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}
