using STS2RitsuLib.Telemetry;

namespace Morpheus;

internal sealed class RunSummaryAdapter(string token) : ITelemetryAdapter
{
    private readonly PostHogTelemetryAdapter _postHog = new("https://us.i.posthog.com", token);

    public string AdapterId => _postHog.AdapterId;
    public string EndpointDescription => _postHog.EndpointDescription;

    public ValueTask<TelemetrySendResult> SendAsync(TelemetryApplicant applicant,
        IReadOnlyList<TelemetryEnvelope> events, CancellationToken cancellationToken = default) =>
        _postHog.SendAsync(applicant, events.Select(ForPostHog).ToArray(), cancellationToken);

    private static TelemetryEnvelope ForPostHog(TelemetryEnvelope source)
    {
        // RitsuLib 会为本地队列附加安装、会话和设备信息。发送时仅保留对局统计与版本。
        var properties = source.Properties
            .Where(p => p.Key.StartsWith("run_", StringComparison.Ordinal) || p.Key is "game_version" or "ritsulib_version")
            .ToDictionary();
        // PostHog 适配器用此字段生成 distinct_id，重试沿用同一个对局编号。
        properties["anonymous_install_id"] = properties["run_id"];
        properties["$process_person_profile"] = false;
        properties["$geoip_disable"] = true;
        return new TelemetryEnvelope
        {
            ApplicantId = source.ApplicantId,
            RequestId = source.RequestId,
            EventName = source.EventName,
            TimestampUtc = source.TimestampUtc,
            Category = source.Category,
            Properties = properties
        };
    }
}
