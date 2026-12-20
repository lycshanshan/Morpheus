using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Patching.Core;

namespace Morpheus;

[ModInitializer(nameof(Initialize))]
public static class Entry
{
    public const string Id = "Morpheus";
    public const string Root = $"res://{Id}";

    public static void Initialize()
    {
        var assembly = typeof(Entry).Assembly;
        var log = new Logger(Id, LogType.Generic);
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, log);
        ModTypeDiscoveryHub.RegisterModAssembly(Id, assembly);
        var patcher = new ModPatcher(Id, log);
        patcher.RegisterPatch<WaltzRounding>();
        KaltonActions.Register(patcher);
        patcher.PatchAll();
        RitsuLibFramework.SubscribeLifecycle<CreatureDiedEvent>(Shaking.RememberDeath, replayCurrentState: false);
        RitsuLibFramework.SubscribeLifecycle<CombatVictoryEvent>(KaltonView.ClearBattlefield, replayCurrentState: false);
        CombatAudio.Register();
        RunTelemetry.Register();
        log.Info("Morpheus initialized.");
    }
}
