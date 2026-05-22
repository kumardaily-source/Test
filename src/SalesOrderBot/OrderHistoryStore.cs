namespace SalesOrderBot;

/// <summary>
/// FR-012 / US-008 — persist processed PO information after successful order
/// creation. Covers TC-029 / TC-030 / TC-031.
/// </summary>
public class OrderHistoryStore
{
    private readonly Dictionary<string, ProcessedPo> _store = new(StringComparer.OrdinalIgnoreCase);
    private readonly Func<DateTime>? _utcNow;

    public OrderHistoryStore(Func<DateTime>? utcNow = null) { _utcNow = utcNow; }

    /// <summary>TC-029 — persist PO after successful save.</summary>
    public ProcessedPo Persist(string poNumber, string salesOrderNumber)
    {
        if (string.IsNullOrWhiteSpace(poNumber))
            throw new ArgumentException("PoNumber required", nameof(poNumber));

        // TC-031 — duplicate history entry prevented.
        if (_store.ContainsKey(poNumber))
            throw new InvalidOperationException($"PO {poNumber} already persisted.");

        var rec = new ProcessedPo
        {
            PoNumber = poNumber,
            SalesOrderNumber = salesOrderNumber,
            ProcessedAt = _utcNow?.Invoke() ?? DateTime.UtcNow
        };
        _store[poNumber] = rec;
        return rec;
    }

    /// <summary>TC-030 — surface write failures via a Try* pattern rather than crashing the pipeline.</summary>
    public bool TryPersist(string poNumber, string salesOrderNumber, out string? error)
    {
        error = null;
        try { Persist(poNumber, salesOrderNumber); return true; }
        catch (Exception ex) { error = ex.Message; return false; }
    }

    public ProcessedPo? Find(string poNumber)
        => _store.TryGetValue(poNumber, out var v) ? v : null;
}

public class ProcessedPo
{
    public string PoNumber { get; set; } = "";
    public string? SalesOrderNumber { get; set; }
    public DateTime ProcessedAt { get; set; }
}
