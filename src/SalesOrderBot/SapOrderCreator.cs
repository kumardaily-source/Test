namespace SalesOrderBot;

/// <summary>
/// FR-005 / FR-006 / FR-007 / FR-008 / US-005 / US-006 — create a sales order
/// in SAP and capture the generated order number. The SAP transaction is
/// abstracted via <see cref="ISapClient"/> so tests can inject a fake.
/// </summary>
public class SapOrderCreator
{
    private readonly ISapClient _sap;
    private readonly CountryMappings _mappings;

    public SapOrderCreator(ISapClient sap, CountryMappings mappings)
    {
        _sap = sap;
        _mappings = mappings;
    }

    /// <summary>FR-005 / US-005 — orchestrates header + line creation and save.</summary>
    public SapOrderResult CreateOrder(OrderRequest req)
    {
        if (req is null) throw new ArgumentNullException(nameof(req));

        var soldTo = _mappings.ResolveSoldToId(req.ShipToCountry);
        var currency = _mappings.ResolveCurrency(req.ShipToCountry);

        // TC-018 — block creation when sold-to is missing.
        if (string.IsNullOrWhiteSpace(soldTo))
            return new SapOrderResult { Success = false, ErrorMessage = $"No sold-to mapping for country '{req.ShipToCountry}'." };
        if (string.IsNullOrWhiteSpace(currency))
            return new SapOrderResult { Success = false, ErrorMessage = $"No currency mapping for country '{req.ShipToCountry}'." };

        // TC-023 — missing material guard.
        if (string.IsNullOrWhiteSpace(req.Material))
            return new SapOrderResult { Success = false, ErrorMessage = "Material is required." };
        // TC-022 — zero quantity rejected. TC-024 — large quantities permitted.
        if (req.Quantity <= 0)
            return new SapOrderResult { Success = false, ErrorMessage = "Quantity must be greater than zero." };

        var header = PopulateHeader(req, soldTo, currency);                                   // FR-006 / TC-017 / TC-020
        var line   = new SapOrderLineItem { Material = req.Material, Quantity = req.Quantity }; // FR-007 / TC-021

        try
        {
            return _sap.SaveOrder(header, new[] { line }); // FR-008 / TC-019 wraps SAP outage
        }
        catch (SapTransactionException ex)
        {
            return new SapOrderResult { Success = false, ErrorMessage = $"SAP unavailable: {ex.Message}" };
        }
    }

    /// <summary>FR-006 / TC-017 / TC-020 — populate header with org defaults + PO data.</summary>
    public SapOrderHeader PopulateHeader(OrderRequest req, string soldTo, string currency)
    {
        return new SapOrderHeader
        {
            OrderType           = "OR",
            SalesOrg            = "1000",
            DistributionChannel = "10",
            Division            = "00",
            SoldToId            = soldTo,
            ShipToId            = soldTo, // same-country default — TC-012
            PoNumber            = req.PoNumber,
            PoDate              = req.PoDate ?? DateTime.UtcNow.Date,
            Currency            = currency
        };
    }
}

/// <summary>Thin SAP abstraction so unit tests don't need a real SAP system.</summary>
public interface ISapClient
{
    SapOrderResult SaveOrder(SapOrderHeader header, IReadOnlyList<SapOrderLineItem> items);
}

/// <summary>TC-019 — raised when SAP transaction is unavailable.</summary>
public class SapTransactionException : Exception
{
    public SapTransactionException(string message) : base(message) { }
}
