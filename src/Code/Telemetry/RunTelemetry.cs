using System.Reflection;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib;
using STS2RitsuLib.Settings;
using STS2RitsuLib.Telemetry;
using STS2RitsuLib.Utils;

namespace Morpheus;

internal static class RunTelemetry
{
    private const string RequestId = "run_summary";

    public static void Register()
    {
        var token = typeof(Entry).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "MorpheusPostHogToken")?.Value;
        if (token == null)
            return;

        TelemetryRegistry.RegisterApplicant(new TelemetryApplicant
        {
            ApplicantId = Entry.Id,
            OwnerModId = Entry.Id,
            DisplayName = Entry.Id,
            Adapter = new RunSummaryAdapter(token),
            Requests = [TelemetryRequest.Custom(RequestId, ModSettingsText.Dynamic(Description))]
        });
        RitsuLibFramework.SubscribeLifecycle<RunEndedEvent>(Capture, replayCurrentState: false);
    }

    private static string Description() => I18N.ResolveCurrentLanguageCode() == "zhs"
        ? "用于平衡调整。在本机使用莫菲丝并结束对局时，向 PostHog 发送对局统计。可随时关闭。"
        : "For balance tuning, send information to PostHog when a local Morpheus run ends. Disable at any time.";

    private static void Capture(RunEndedEvent ended)
    {
        var client = TelemetryApi.GetClient(Entry.Id);
        var manager = RunManager.Instance;
        if (!client.IsEnabled(RequestId) || !manager.ShouldSave || manager.NetService.Type == NetGameType.Replay)
            return;

        var player = ended.Run.Players.FirstOrDefault(p => p.NetId == LocalContext.NetId);
        if (player?.CharacterId != ModelDb.Character<MorpheusCharacter>().Id)
            return;

        client.Capture("morpheus_run", RequestId, RunSummary.Build(ended, player));
    }
}
