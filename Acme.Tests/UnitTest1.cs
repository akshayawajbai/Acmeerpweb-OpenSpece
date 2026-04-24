using Acme.Application.DTOs;
using Acme.Application.Features.LedgerGroupFeature;
using Acme.Application.Interfaces;
using Acme_ERP.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Acme.Tests;

public class LedgerGroupServiceTests
{
    [Fact]
    public async Task Add_ShouldThrow_WhenGroupCodeMissing()
    {
        var repo = new Mock<ILedgerGroupRepository>(MockBehavior.Strict);
        var service = new LedgerGroupService(repo.Object);

        var request = new LedgerGroupCreateRequestDto
        {
            GroupCode = "",
            LedgerGroup = "Assets"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.Add(request));
    }

    [Fact]
    public async Task Update_ShouldThrow_WhenRouteAndPayloadIdsMismatch()
    {
        var repo = new Mock<ILedgerGroupRepository>(MockBehavior.Strict);
        var service = new LedgerGroupService(repo.Object);

        var request = new LedgerGroupUpdateRequestDto
        {
            GroupId = 10,
            GroupCode = "LG010",
            LedgerGroup = "Liabilities"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.Update(12, request));
    }

    [Fact]
    public async Task GetAll_ShouldForwardDisplayLanguageFlag()
    {
        var expected = new List<LedgerGroupListItemDto>
        {
            new() { GroupId = 1, LedgerGroup = "Assets", ParentGroupId = 0, ImageId = 1 }
        };

        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.GetAllAsync(1)).ReturnsAsync(expected);

        var service = new LedgerGroupService(repo.Object);
        var result = await service.GetAll(1);

        Assert.Single(result);
        Assert.Equal("Assets", result[0].LedgerGroup);
        repo.Verify(x => x.GetAllAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetByNature_ShouldCallHybridReadPath()
    {
        var expected = new List<LedgerGroupWithLedgerDto>
        {
            new()
            {
                groupId = 1,
                groupName = "Assets",
                ledgers = new List<LedgerDto>
                {
                    new() { LedgerId = 10, LedgerName = "Cash", GroupId = 1 }
                }
            }
        };

        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.GetByNatureAsync(5)).ReturnsAsync(expected);

        var service = new LedgerGroupService(repo.Object);
        var result = await service.GetByNature(5);

        Assert.Single(result);
        Assert.Single(result[0].ledgers!);
        Assert.Equal("Cash", result[0].ledgers![0].LedgerName);
        repo.Verify(x => x.GetByNatureAsync(5), Times.Once);
    }

    [Fact]
    public async Task Update_ShouldUseRouteId_ForRepositoryCall()
    {
        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.UpdateAsync(12, It.IsAny<LedgerGroupUpdateRequestDto>())).ReturnsAsync(true);

        var service = new LedgerGroupService(repo.Object);
        var request = new LedgerGroupUpdateRequestDto
        {
            GroupId = null,
            GroupCode = "LG012",
            LedgerGroup = "Equity"
        };

        var updated = await service.Update(12, request);

        Assert.True(updated);
        repo.Verify(x => x.UpdateAsync(12, request), Times.Once);
    }

    [Fact]
    public async Task Controller_GetById_ShouldReturnNotFound_WhenMissing()
    {
        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.GetByIdAsync(11)).ReturnsAsync((LedgerGroupResponseDto?)null);

        var service = new LedgerGroupService(repo.Object);
        var controller = new LedgerGroupController(service);

        var result = await controller.GetById(11);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Controller_GetByNature_ShouldReturnOk_WithHybridPayload()
    {
        var payload = new List<LedgerGroupWithLedgerDto>
        {
            new()
            {
                groupId = 3,
                groupName = "Liabilities",
                ledgers = new List<LedgerDto>()
            }
        };

        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.GetByNatureAsync(2)).ReturnsAsync(payload);

        var service = new LedgerGroupService(repo.Object);
        var controller = new LedgerGroupController(service);

        var result = await controller.GetByNature(2);

        var ok = Assert.IsType<OkObjectResult>(result);
        var model = Assert.IsAssignableFrom<List<LedgerGroupWithLedgerDto>>(ok.Value);
        Assert.Single(model);
        Assert.Equal("Liabilities", model[0].groupName);
    }

    [Fact]
    public async Task Controller_Create_ShouldReturnCreated_WithGroupId()
    {
        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.AddAsync(It.IsAny<LedgerGroupCreateRequestDto>())).ReturnsAsync(25);

        var service = new LedgerGroupService(repo.Object);
        var controller = new LedgerGroupController(service);

        var request = new LedgerGroupCreateRequestDto
        {
            GroupCode = "LG025",
            LedgerGroup = "Current Assets"
        };

        var result = await controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var payload = Assert.IsType<Dictionary<string, object>>(created.Value!
            .GetType()
            .GetProperties()
            .ToDictionary(prop => prop.Name, prop => prop.GetValue(created.Value!)!));
        Assert.Equal(25, payload["groupId"]);
    }

    [Fact]
    public async Task Controller_Update_ShouldReturnNotFound_WhenRepositoryReturnsFalse()
    {
        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.UpdateAsync(12, It.IsAny<LedgerGroupUpdateRequestDto>())).ReturnsAsync(false);

        var service = new LedgerGroupService(repo.Object);
        var controller = new LedgerGroupController(service);

        var request = new LedgerGroupUpdateRequestDto
        {
            GroupCode = "LG012",
            LedgerGroup = "Equity"
        };

        var result = await controller.Update(12, request);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Controller_Delete_ShouldReturnOk_WhenDeleted()
    {
        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.DeleteAsync(7)).ReturnsAsync(true);

        var service = new LedgerGroupService(repo.Object);
        var controller = new LedgerGroupController(service);

        var result = await controller.Delete(7);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Controller_GetAll_ShouldReturnOk_WithListPayload()
    {
        var expected = new List<LedgerGroupListItemDto>
        {
            new() { GroupId = 1, LedgerGroup = "Assets", ParentGroupId = null, ImageId = null }
        };

        var repo = new Mock<ILedgerGroupRepository>();
        repo.Setup(x => x.GetAllAsync(1)).ReturnsAsync(expected);

        var service = new LedgerGroupService(repo.Object);
        var controller = new LedgerGroupController(service);

        var result = await controller.GetAll(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var model = Assert.IsAssignableFrom<List<LedgerGroupListItemDto>>(ok.Value);
        Assert.Single(model);
        Assert.Null(model[0].ParentGroupId);
    }
}
