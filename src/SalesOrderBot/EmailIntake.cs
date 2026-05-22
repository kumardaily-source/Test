using System.Text.RegularExpressions;

namespace SalesOrderBot;

/// <summary>
/// Reads incoming order request emails (FR-001 / US-001) and decides whether
/// they match the standard template (BR-04, FR-011, US-010) or should be
/// rejected as free-text.
/// </summary>
public class EmailIntake
{
    private static readonly string[] RequiredSections =
        { "po number", "customer", "ship-to", "material", "quantity" };

    /// <summary>
    /// FR-001 / US-001 — accept an email if it carries the standard or the
    /// simplified two-column template (FR-011 / US-010).
    /// </summary>
    public bool IsStandardTemplate(string emailBody)
    {
        if (string.IsNullOrWhiteSpace(emailBody)) return false;
        var lower = emailBody.ToLowerInvariant();
        return RequiredSections.All(s => lower.Contains(s));
    }

    /// <summary>FR-011 / US-010 — alternative robot-friendly two-column layout.</summary>
    public bool IsSimplifiedTwoColumnTemplate(string emailBody)
    {
        if (string.IsNullOrWhiteSpace(emailBody)) return false;
        // Simplified template uses "Key : Value" lines with no prose paragraphs.
        var lines = emailBody.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var kvLines = lines.Count(l => Regex.IsMatch(l, @"^\s*[A-Za-z][A-Za-z ]+:\s*\S"));
        return kvLines >= 4 && kvLines == lines.Length;
    }

    /// <summary>BR-04 / TC-002 — reject prose free-text emails that aren't templates.</summary>
    public bool IsFreeTextEmail(string emailBody)
        => !IsStandardTemplate(emailBody) && !IsSimplifiedTwoColumnTemplate(emailBody);

    /// <summary>TC-038 — reject messy multi-column layouts robot can't parse.</summary>
    public bool IsUnreadableMultiColumnLayout(string emailBody)
    {
        if (string.IsNullOrWhiteSpace(emailBody)) return false;
        return emailBody.Contains("|||") || Regex.IsMatch(emailBody, @"(\t{3,})");
    }

    /// <summary>TC-004 — validate that every required section is present.</summary>
    public ValidationOutcome ValidateRequiredSections(string emailBody)
    {
        var lower = (emailBody ?? "").ToLowerInvariant();
        var missing = RequiredSections.Where(s => !lower.Contains(s)).ToList();
        return missing.Count == 0
            ? ValidationOutcome.Ok()
            : ValidationOutcome.Fail(missing.Select(m => $"Missing section: {m}").ToArray());
    }
}
