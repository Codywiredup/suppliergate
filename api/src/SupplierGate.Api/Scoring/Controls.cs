namespace SupplierGate.Api.Scoring;

public record Control(string Id, string Name);

/// <summary>The NIST SP 800-171 Rev 2 controls that suppliers are assessed against.</summary>
public static class Controls
{
    public static IReadOnlyList<Control> All { get; } =
    [
        new("3.1.1", "Limit system access to authorized users"),
        new("3.2.1", "Make users aware of security risks"),
        new("3.3.1", "Create and keep audit logs"),
        new("3.4.1", "Maintain baseline configurations and system inventories"),
        new("3.5.3", "Use multifactor authentication"),
        new("3.6.1", "Have an incident response capability"),
        new("3.8.9", "Protect backups that contain CUI"),
        new("3.13.16", "Protect CUI at rest"),
        new("3.14.1", "Find and fix system flaws promptly"),
        new("3.14.2", "Protect against malicious code")
    ];

    private static readonly HashSet<string> KnownIds = [.. All.Select(c => c.Id)];

    public static bool IsKnown(string id) => KnownIds.Contains(id);
}
