namespace SHADOW.Core;

/// <summary>
/// A single immutable message exchanged in a SHADOW conversation.
/// Provider-specific request/response types must be mapped to this model.
/// </summary>
public sealed record ChatMessage
{
    private ChatMessage(string role, string content, DateTimeOffset createdAt)
    {
        Role = role;
        Content = content;
        CreatedAt = createdAt;
    }

    public string Role { get; }
    public string Content { get; }
    public DateTimeOffset CreatedAt { get; }

    public static ChatMessage Create(string role, string content, DateTimeOffset? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("A message role is required.", nameof(role));

        var normalizedRole = role.Trim().ToLowerInvariant();
        if (normalizedRole is not ("system" or "user" or "assistant" or "tool"))
            throw new ArgumentOutOfRangeException(nameof(role), role, "Role must be system, user, assistant, or tool.");

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Message content cannot be empty.", nameof(content));

        return new ChatMessage(normalizedRole, content.Trim(), createdAt ?? DateTimeOffset.UtcNow);
    }
}
