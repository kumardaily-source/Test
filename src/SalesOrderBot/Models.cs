namespace SalesOrderBot;

/// <summary>
/// Inbound order request parsed from a standard email template.
/// Covers fields required by FR-002 / US-002 (PO, customer, address, product, quantity).
/// </summary>
public class OrderRequest
{
    public string PoNumber { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string ShipToCountry { get; set; } = "";
    public string ShipToPostalCode { get; set; } = "";
    public string ShipToCity { get; set; } = "";
    public string ShipToStreet { get; set; } = "";
    public string Material { get; set; } = "";
    public int Quantity { get; set; }
    public DateTime? PoDate { get; set; }
    public string RawSubject { get; set; } = "";
    public string RawBody { get; set; } = "";
}

/// <summary>Header for the SAP sales order — FR-006 / US-005.</summary>
public class SapOrderHeader
{
    public string OrderType { get; set; } = "OR";
    public string SalesOrg { get; set; } = "1000";
    public string DistributionChannel { get; set; } = "10";
    public string Division { get; set; } = "00";
    public string SoldToId { get; set; } = "";
    public string ShipToId { get; set; } = "";
    public string PoNumber { get; set; } = "";
    public DateTime PoDate { get; set; }
    public string Currency { get; set; } = "";
}

/// <summary>Line item for the SAP sales order — FR-007 / US-006.</summary>
public class SapOrderLineItem
{
    public string Material { get; set; } = "";
    public int Quantity { get; set; }
}

/// <summary>Final result returned after FR-008 / US-006 save.</summary>
public class SapOrderResult
{
    public bool Success { get; set; }
    public string? SalesOrderNumber { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>Classification of an inbound message after FR-010 / US-009 routing.</summary>
public enum ChangeRequestKind
{
    NewOrder = 0,
    ItemAddition = 1,
    QuantityChange = 2,
    Cancellation = 3,
    FollowUp = 4,
    Unknown = 99
}

public class ValidationOutcome
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; } = new();
    public static ValidationOutcome Ok() => new() { IsValid = true };
    public static ValidationOutcome Fail(params string[] errors)
    {
        var v = new ValidationOutcome { IsValid = false };
        v.Errors.AddRange(errors);
        return v;
    }
}
