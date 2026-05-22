using Xunit;

namespace SalesOrderBot.Tests;

public class DuplicateAndHistoryTests
{
    [Fact(DisplayName = "TC-025 Allow first-time PO number")]
    public void TC_025_AllowFirstTimePoNumber()
    {
        var sut = new DuplicateChecker(new InMemoryDuplicateStore());
        Assert.True(sut.IsFirstTimePo("PO-NEW"));
    }

    [Fact(DisplayName = "TC-026 Block duplicate PO number")]
    public void TC_026_BlockDuplicatePoNumber()
    {
        var store = new InMemoryDuplicateStore();
        store.Add("PO-DUP");
        var sut = new DuplicateChecker(store);
        Assert.True(sut.IsDuplicatePo("PO-DUP"));
    }

    [Fact(DisplayName = "TC-027 Handle duplicate store outage")]
    public void TC_027_HandleDuplicateStoreOutage()
    {
        var sut = new DuplicateChecker(new ThrowingStore());
        var ok = sut.TryIsDuplicatePo("PO-X", out var err);
        Assert.False(ok);
        Assert.NotNull(err);
    }

    [Fact(DisplayName = "TC-028 Detect repeated email with same PO and different wording")]
    public void TC_028_DetectRepeatedEmailWithSamePoAndDifferentWording()
    {
        var store = new InMemoryDuplicateStore();
        store.Add("PO-77");
        var sut = new DuplicateChecker(store);
        Assert.True(sut.IsDuplicateEvenWithDifferentWording("PO-77", "Hi can you place this again?"));
    }

    [Fact(DisplayName = "TC-029 Persist PO after successful save")]
    public void TC_029_PersistPoAfterSuccessfulSave()
    {
        var hist = new OrderHistoryStore();
        var rec = hist.Persist("PO-100", "SO-1");
        Assert.Equal("PO-100", rec.PoNumber);
        Assert.NotNull(hist.Find("PO-100"));
    }

    [Fact(DisplayName = "TC-030 Handle history write failure")]
    public void TC_030_HandleHistoryWriteFailure()
    {
        var hist = new OrderHistoryStore();
        Assert.False(hist.TryPersist("", "SO-1", out var err));
        Assert.NotNull(err);
    }

    [Fact(DisplayName = "TC-031 Prevent duplicate history entry")]
    public void TC_031_PreventDuplicateHistoryEntry()
    {
        var hist = new OrderHistoryStore();
        hist.Persist("PO-200", "SO-2");
        Assert.False(hist.TryPersist("PO-200", "SO-2", out var err));
        Assert.NotNull(err);
    }

    private class ThrowingStore : IDuplicateStore
    {
        public bool Contains(string poNumber) => throw new InvalidOperationException("store outage");
        public void Add(string poNumber) => throw new InvalidOperationException("store outage");
    }
}
