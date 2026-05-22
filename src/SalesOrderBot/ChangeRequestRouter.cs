using System.Text.RegularExpressions;

namespace SalesOrderBot;

/// <summary>
/// BR-06 / FR-010 / US-009 — classify inbound messages and route post-creation
/// change requests out of the automated path. Covers TC-032 .. TC-035.
/// </summary>
public class ChangeRequestRouter
{
    /// <summary>FR-010 — main classification entry point.</summary>
    public ChangeRequestKind Classify(string subject, string body)
    {
        var text = ((subject ?? "") + " " + (body ?? "")).ToLowerInvariant();
        if (IsCancellation(text))   return ChangeRequestKind.Cancellation;      // TC-034
        if (IsQuantityChange(text)) return ChangeRequestKind.QuantityChange;    // TC-033
        if (IsItemAddition(text))   return ChangeRequestKind.ItemAddition;      // TC-032
        if (IsFollowUp(text))       return ChangeRequestKind.FollowUp;          // TC-035
        return ChangeRequestKind.NewOrder;
    }

    public bool ShouldRouteToManual(ChangeRequestKind kind)
        => kind is ChangeRequestKind.ItemAddition
                or ChangeRequestKind.QuantityChange
                or ChangeRequestKind.Cancellation;

    /// <summary>TC-035 — follow-up emails (Re:/Fwd:) on an existing PO are not new orders.</summary>
    public bool IsLikelyFollowUp(string subject)
        => !string.IsNullOrEmpty(subject)
           && Regex.IsMatch(subject, @"^\s*(re:|fwd:|fw:)", RegexOptions.IgnoreCase);

    private static bool IsCancellation(string t)
        => t.Contains("cancel") || t.Contains("withdraw");
    private static bool IsQuantityChange(string t)
        => t.Contains("change quantity") || t.Contains("update qty") || t.Contains("revise quantity");
    private static bool IsItemAddition(string t)
        => t.Contains("add item") || t.Contains("additional line") || t.Contains("add material");
    private static bool IsFollowUp(string t)
        => t.StartsWith("re:") || t.StartsWith("fwd:") || t.StartsWith("fw:");
}
