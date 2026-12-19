using HarmonyLib;
using STS2RitsuLib.Patching.Models;

namespace Morpheus;

internal sealed class IndependentBlock : IPatchMethod
{
    public static string PatchId => "kalton.block";
    public static ModPatchTarget[] GetTargets() => [new(typeof(CreatureCmd), "GetDamageResults")];

    public static void Prefix(Creature target, ref decimal damage, ValueProp props, Creature? dealer,
        CardModel? cardSource, DamagePreviewTiming timing, out Protection? __state) =>
        __state = Protection.BeforeBlock(target, ref damage, props, dealer, cardSource, timing);

    public static void Postfix(DamageResults __result, Protection? __state)
    {
        // 玩家完全格挡时仍有卡尔顿的份额，由原版在正式应用结果时结算。
        if (__state != null && !__result.beforeOstyHpLossModifiers.Contains(__state))
            __result.beforeOstyHpLossModifiers.Add(__state);
    }

    private static Player? SharedBlockOwner(Creature unit) => unit.Monster is Kalton ? null : unit.PetOwner;

    // 仅在原版选取抵挡伤害的格挡池时，让卡尔顿使用自身格挡。
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions) =>
        instructions.MethodReplacer(AccessTools.PropertyGetter(typeof(Creature), nameof(Creature.PetOwner)),
            AccessTools.Method(typeof(IndependentBlock), nameof(SharedBlockOwner)));
}
