using MegaCrit.Sts2.Core.Hooks;

namespace Morpheus;

[RegisterPower]
public sealed class BadDreamPower : DreamDebuff
{
    private const decimal Factor = 1.5m;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("StartleDamage", 0)];

    public override MegaCrit.Sts2.Core.Localization.LocString Description
    {
        get
        {
            // DynamicVar 显示时只取整数，倍率保留小数。
            var description = base.Description;
            description.Add("Factor", Factor);
            return description;
        }
    }

    internal decimal StartleDamage => Amount * Factor * (1 + Dream.Total<NightmarePower>(Owner) / 100m);

    public override Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power.Owner == Owner || power is NightmarePower or ResidualFearPower)
        {
            decimal damage = Hook.ModifyDamage(CombatState.RunState, CombatState, Owner, null, StartleDamage,
                ValueProp.Unpowered, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
            DynamicVars["StartleDamage"].BaseValue = (int)damage;
            if (Owner.GetPower<AwarenessPower>() is { } alert)
                alert.DynamicVars["Threshold"].BaseValue = Amount;
        }
        return Task.CompletedTask;
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<AwarenessPower>()];
    public override Task AfterRemoved(Creature oldOwner) => PowerCmd.Remove<AwarenessPower>(oldOwner);
}
