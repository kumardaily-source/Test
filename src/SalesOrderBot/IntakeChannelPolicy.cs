namespace SalesOrderBot;

/// <summary>
/// US-011 — documents which intake channels are in scope today versus a future
/// redesign. Covers TC-039 / TC-040 / TC-041.
/// </summary>
public class IntakeChannelPolicy
{
    public enum Channel
    {
        Email = 0,        // TC-039 — current operating model
        Ui = 1,           // TC-040 — future redesign dependency
        Portal = 2,       // TC-041 — out of scope today
        FileDrop = 3
    }

    public bool IsCurrentOperatingModel(Channel c) => c == Channel.Email;
    public bool IsFutureRedesignDependency(Channel c) => c == Channel.Ui;
    public bool IsInScopeToday(Channel c) => c == Channel.Email;
    public string Reason(Channel c) => c switch
    {
        Channel.Email    => "Email-based intake is the current operating model.",
        Channel.Ui       => "UI intake is a future redesign dependency.",
        Channel.Portal   => "Portal intake is not supported in current scope.",
        Channel.FileDrop => "File-drop intake is not supported in current scope.",
        _                => "Unknown intake channel."
    };
}
