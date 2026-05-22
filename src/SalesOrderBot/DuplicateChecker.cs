namespace SalesOrderBot;

/// <summary>
/// BR-05 / FR-009 / US-007 — duplicate PO detection. Backed by an injected
/// <see cref="IDuplicateStore"/> so tests can simulate outages (TC-027).
/// </summary>
public class DuplicateChecker
{
    private readonly IDuplicateStore _store;

    public DuplicateChecker(IDuplicateStore store) { _store = store; }

    /// <summary>TC-025 — first-time PO numbers are allowed.</summary>
    public bool IsFirstTimePo(string poNumber)
        => !string.IsNullOrWhiteSpace(poNumber) && !_store.Contains(poNumber);

    /// <summary>TC-026 — duplicate PO numbers are blocked.</summary>
    public bool IsDuplicatePo(string poNumber)
        => !string.IsNullOrWhiteSpace(poNumber) && _store.Contains(poNumber);

    /// <summary>TC-028 — same PO with different wording should still be detected as duplicate.</summary>
    public bool IsDuplicateEvenWithDifferentWording(string poNumber, string _ignoredBody)
        => IsDuplicatePo(poNumber);

    /// <summary>TC-027 — wrap store outage as a typed failure rather than crashing.</summary>
    public bool TryIsDuplicatePo(string poNumber, out string? error)
    {
        error = null;
        try { return IsDuplicatePo(poNumber); }
        catch (Exception ex) { error = ex.Message; return false; }
    }
}

public interface IDuplicateStore
{
    bool Contains(string poNumber);
    void Add(string poNumber);
}

public class InMemoryDuplicateStore : IDuplicateStore
{
    private readonly HashSet<string> _seen = new(StringComparer.OrdinalIgnoreCase);
    public bool Contains(string poNumber) => _seen.Contains(poNumber);
    public void Add(string poNumber) => _seen.Add(poNumber);
}
