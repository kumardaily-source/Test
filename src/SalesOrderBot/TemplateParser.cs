using System.Globalization;
using System.Text.RegularExpressions;

namespace SalesOrderBot;

/// <summary>
/// FR-002 / US-002 — extract PO number, customer, address, product, quantity
/// from a template email into an <see cref="OrderRequest"/>.
/// Also handles TC-006 postal-code/city split and TC-008 PO-date parsing.
/// </summary>
public class TemplateParser
{
    private static readonly Regex KvLine =
        new(@"^\s*(?<k>[A-Za-z][A-Za-z /-]+?)\s*:\s*(?<v>.+?)\s*$", RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex PostalCity =
        new(@"^\s*(?<zip>[A-Z0-9 -]{3,10})\s+(?<city>[A-Za-z][A-Za-z .'-]+)\s*$", RegexOptions.Compiled);

    public OrderRequest Parse(string emailBody)
    {
        var req = new OrderRequest { RawBody = emailBody ?? "" };
        if (string.IsNullOrWhiteSpace(emailBody)) return req;

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match m in KvLine.Matches(emailBody))
            map[m.Groups["k"].Value.Trim()] = m.Groups["v"].Value.Trim();

        req.PoNumber         = Get(map, "PO Number", "PO");
        req.CustomerName     = Get(map, "Customer", "Customer Name");
        req.ShipToCountry    = Get(map, "Ship-to Country", "Country");
        req.ShipToStreet     = Get(map, "Ship-to Street", "Street");
        req.Material         = Get(map, "Material", "Product");
        req.Quantity         = TryParseInt(Get(map, "Quantity", "Qty"));

        var addressLine = Get(map, "Ship-to City", "City");
        if (PostalCity.Match(addressLine) is { Success: true } pc)
        {
            req.ShipToPostalCode = pc.Groups["zip"].Value.Trim();
            req.ShipToCity = pc.Groups["city"].Value.Trim();
        }
        else
        {
            req.ShipToCity = addressLine;
        }

        var dateRaw = Get(map, "PO Date", "Date");
        if (TryParsePoDate(dateRaw, out var dt))
            req.PoDate = dt;

        return req;
    }

    /// <summary>TC-006 — split combined "12345 Berlin" or "SW1A 1AA London" lines.</summary>
    public (string Postal, string City) SplitPostalCodeAndCity(string combined)
    {
        var m = PostalCity.Match(combined ?? "");
        return m.Success
            ? (m.Groups["zip"].Value.Trim(), m.Groups["city"].Value.Trim())
            : ("", combined ?? "");
    }

    /// <summary>TC-008 — robust PO-date parsing, returns false on malformed input.</summary>
    public bool TryParsePoDate(string raw, out DateTime parsed)
    {
        parsed = default;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        var formats = new[] { "yyyy-MM-dd", "dd.MM.yyyy", "dd/MM/yyyy", "MM/dd/yyyy", "d MMM yyyy" };
        return DateTime.TryParseExact(raw.Trim(), formats, CultureInfo.InvariantCulture,
                                      DateTimeStyles.None, out parsed);
    }

    /// <summary>TC-005 / TC-007 — ensure all critical fields exist on the parsed request.</summary>
    public ValidationOutcome ValidateExtractedFields(OrderRequest r)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(r.PoNumber))      errors.Add("PoNumber missing");
        if (string.IsNullOrWhiteSpace(r.CustomerName))  errors.Add("CustomerName missing");
        if (string.IsNullOrWhiteSpace(r.ShipToCountry)) errors.Add("ShipToCountry missing");
        if (string.IsNullOrWhiteSpace(r.Material))      errors.Add("Material missing");
        if (r.Quantity <= 0)                            errors.Add("Quantity missing or zero");
        return errors.Count == 0 ? ValidationOutcome.Ok() : ValidationOutcome.Fail(errors.ToArray());
    }

    private static string Get(Dictionary<string, string> map, params string[] keys)
    {
        foreach (var k in keys)
            if (map.TryGetValue(k, out var v)) return v;
        return "";
    }

    private static int TryParseInt(string s) => int.TryParse(s, out var n) ? n : 0;
}
