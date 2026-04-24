using Acme.Domain.Entities;
using Acme.Infrastructure.Persistence;
using Acme.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Acme.Tests;

public class LedgerGroupRepositoryTests
{
    [Fact]
    public async Task GetByNatureAsync_ShouldReturnEmpty_WhenNoMatchingGroups()
    {
        await using var context = CreateContext();
        context.LedgerGroup.Add(new LedgerGroup { GroupId = 1, NatureId = 9, LedgerGroups = "Other" });
        await context.SaveChangesAsync();

        var repository = new LedgerGroupRepository(context);

        var result = await repository.GetByNatureAsync(1);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByNatureAsync_ShouldReturnGroups_WithEmptyLedgers_WhenNoLedgersMapped()
    {
        await using var context = CreateContext();
        context.LedgerGroup.Add(new LedgerGroup { GroupId = 7, NatureId = 2, LedgerGroups = "Assets" });
        await context.SaveChangesAsync();

        var repository = new LedgerGroupRepository(context);

        var result = await repository.GetByNatureAsync(2);

        var group = Assert.Single(result);
        Assert.Equal(7, group.groupId);
        Assert.NotNull(group.ledgers);
        Assert.Empty(group.ledgers!);
    }

    [Fact]
    public async Task GetByNatureAsync_ShouldFilterByNature_AndAttachOnlyMatchingLedgers()
    {
        await using var context = CreateContext();
        context.LedgerGroup.AddRange(
            new LedgerGroup { GroupId = 10, NatureId = 3, LedgerGroups = "Income" },
            new LedgerGroup { GroupId = 11, NatureId = 3, LedgerGroups = "Expense" },
            new LedgerGroup { GroupId = 12, NatureId = 4, LedgerGroups = "Liability" });
        context.Ledgers.AddRange(
            new Ledger { LedgerId = 100, GroupId = 10, LedgerName = "Sales" },
            new Ledger { LedgerId = 101, GroupId = 11, LedgerName = "Rent" },
            new Ledger { LedgerId = 102, GroupId = 12, LedgerName = "Loan" });
        await context.SaveChangesAsync();

        var repository = new LedgerGroupRepository(context);

        var result = await repository.GetByNatureAsync(3);

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, x => x.groupId == 12);
        Assert.Contains(result.Single(x => x.groupId == 10).ledgers!, x => x.LedgerName == "Sales");
        Assert.Contains(result.Single(x => x.groupId == 11).ledgers!, x => x.LedgerName == "Rent");
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
