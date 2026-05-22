namespace SalesOrderBot;

/// <summary>
/// BR-01 / BR-02 — top-level orchestrator that automates sales-order creation
/// from a standard email template, reducing manual SAP data entry. Wires
/// EmailIntake → TemplateParser → CountryMappings → SapOrderCreator →
/// DuplicateChecker → OrderHistoryStore → ChangeRequestRouter.
/// </summary>
public class OrderProcessor
{
    private readonly EmailIntake _intake;
    private readonly TemplateParser _parser;
    private readonly CountryMappings _mappings;
    private readonly SapOrderCreator _sapCreator;
    private readonly DuplicateChecker _duplicates;
    private readonly OrderHistoryStore _history;
    private readonly ChangeRequestRouter _router;

    public OrderProcessor(
        EmailIntake intake,
        TemplateParser parser,
        CountryMappings mappings,
        SapOrderCreator sapCreator,
        DuplicateChecker duplicates,
        OrderHistoryStore history,
        ChangeRequestRouter router)
    {
        _intake = intake; _parser = parser; _mappings = mappings;
        _sapCreator = sapCreator; _duplicates = duplicates;
        _history = history; _router = router;
    }

    /// <summary>BR-01 — convert a raw email into an SAP sales order end-to-end.</summary>
    public SapOrderResult Process(string subject, string body)
    {
        // BR-06 / FR-010 — route change/cancellation/follow-up out.
        var kind = _router.Classify(subject, body);
        if (_router.ShouldRouteToManual(kind))
            return new SapOrderResult { Success = false, ErrorMessage = $"Routed to manual ({kind})." };
        if (kind == ChangeRequestKind.FollowUp)
            return new SapOrderResult { Success = false, ErrorMessage = "Follow-up email, no new order." };

        // BR-04 / FR-001 / TC-002 — reject free-text.
        if (_intake.IsFreeTextEmail(body))
            return new SapOrderResult { Success = false, ErrorMessage = "Free-text emails are not supported." };

        var req = _parser.Parse(body);
        req.RawSubject = subject ?? "";

        var validation = _parser.ValidateExtractedFields(req);
        if (!validation.IsValid)
            return new SapOrderResult { Success = false, ErrorMessage = string.Join("; ", validation.Errors) };

        // BR-05 / FR-009 — duplicate check.
        if (_duplicates.IsDuplicatePo(req.PoNumber))
            return new SapOrderResult { Success = false, ErrorMessage = $"PO {req.PoNumber} already processed." };

        var sapResult = _sapCreator.CreateOrder(req);
        if (sapResult.Success && !string.IsNullOrWhiteSpace(sapResult.SalesOrderNumber))
        {
            _history.TryPersist(req.PoNumber, sapResult.SalesOrderNumber, out _);
        }
        return sapResult;
    }
}
