using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace SHADOW.Core;

/// <summary>
/// Streams Server-Sent Events from an OpenAI-compatible /chat/completions endpoint.
/// The supplied HttpClient is owned by the application and should be reused.
/// </summary>
public sealed class OpenAiCompatibleChatProvider : IChatProvider
{
    private readonly HttpClient _httpClient;
    private readonly ChatProviderOptions _options;

    public OpenAiCompatibleChatProvider(HttpClient httpClient, ChatProviderOptions options)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _options.Validate();
    }

    public async IAsyncEnumerable<string> StreamReplyAsync(
        IReadOnlyList<ChatMessage> conversation,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(conversation);
        if (conversation.Count == 0)
            throw new ArgumentException("At least one conversation message is required.", nameof(conversation));

        var endpoint = new Uri(_options.BaseUri.ToString().TrimEnd('/') + "/chat/completions");
        var payload = new
        {
            model = _options.Model,
            stream = true,
            messages = conversation.Select(m => new { role = m.Role, content = m.Content })
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await _httpClient.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            throw new HttpRequestException(
                $"Chat provider returned {(int)response.StatusCode} ({response.ReasonPhrase}). {Limit(detail, 1200)}",
                null, response.StatusCode);
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        while (await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false) is { } line)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!line.StartsWith("data:", StringComparison.Ordinal))
                continue;

            var data = line[5..].Trim();
            if (data.Length == 0)
                continue;
            if (data == "[DONE]")
                yield break;

            string? token;
            try
            {
                using var document = JsonDocument.Parse(data);
                token = document.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("delta")
                    .TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.String
                        ? content.GetString()
                        : null;
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("The chat provider sent an invalid streaming event.", ex);
            }
            catch (KeyNotFoundException)
            {
                continue; // Ignore provider metadata events without a text delta.
            }

            if (!string.IsNullOrEmpty(token))
                yield return token;
        }
    }

    private static string Limit(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength] + "…";
}
