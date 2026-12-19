using MegaCrit.Sts2.Core.Hooks;
using STS2RitsuLib.Patching.Models;

namespace Morpheus;

internal sealed class WaltzRounding : IPatchMethod
{
    public static string PatchId => "dreams.waltz.round";
    public static ModPatchTarget[] GetTargets() => [new(typeof(Hook), "ModifyDamageInternal")];

    // 预览与实伤共用逐目标计算的结果，所有倍率生效后只取整一次。
    public static void Postfix(List<AbstractModel> modifiers, ref decimal __result)
    {
        if (modifiers.Any(model => model is WaltzPower))
            __result = decimal.Round(__result, MidpointRounding.AwayFromZero);
    }
}
