using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WaterTracker.Api.Controllers;
using WaterTracker.Application.DTOs.WaterIntake;
using WaterTracker.Application.Interfaces;

namespace WaterTracker.Tests;

public class WaterIntakeControllerTests
{
    private static WaterIntakeController CreateController(Mock<IWaterIntakeService> serviceMock, string userId = "user-1")
    {
        var controller = new WaterIntakeController(serviceMock.Object);

        // Build a fake user principal with NameIdentifier claim
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = principal
            }
        };

        return controller;
    }

    [Fact]
    public async Task Create_ReturnsOk_WithCreatedDto()
    {
        // Arrange
        var serviceMock = new Mock<IWaterIntakeService>();
        var controller = CreateController(serviceMock);

        var request = new WaterIntakeCreateRequest(
            DateOnly.FromDateTime(DateTime.UtcNow),
            500);

        var expectedDto = new WaterIntakeDto(Guid.NewGuid(), request.Date, request.AmountMl);

        serviceMock
            .Setup(s => s.CreateAsync("user-1", request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedDto);

        // Act
        var result = await controller.Create(request, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<WaterIntakeDto>(okResult.Value);
        Assert.Equal(expectedDto.Id, dto.Id);
        Assert.Equal(expectedDto.Date, dto.Date);
        Assert.Equal(expectedDto.AmountMl, dto.AmountMl);
    }

    [Fact]
    public async Task GetByDate_ReturnsOk_WithListOfDtos()
    {
        // Arrange
        var serviceMock = new Mock<IWaterIntakeService>();
        var controller = CreateController(serviceMock);

        var date = DateOnly.FromDateTime(DateTime.UtcNow.Date);

        var items = new List<WaterIntakeDto>
        {
            new(Guid.NewGuid(), date, 300),
            new(Guid.NewGuid(), date, 700)
        };

        serviceMock
            .Setup(s => s.GetByDateAsync("user-1", date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);

        // Act
        var result = await controller.GetByDate(date, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IReadOnlyList<WaterIntakeDto>>(okResult.Value);
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public async Task Delete_CallsServiceAndReturnsNoContent()
    {
        // Arrange
        var serviceMock = new Mock<IWaterIntakeService>();
        var controller = CreateController(serviceMock);
        var id = Guid.NewGuid();

        // Act
        var result = await controller.Delete(id, CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);
        serviceMock.Verify(s => s.DeleteAsync("user-1", id, It.IsAny<CancellationToken>()), Times.Once);
    }
}

