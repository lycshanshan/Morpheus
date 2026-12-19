namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class MintSting() : DreamCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move), new EnergyVar(2), new IntVar("RemoveSleep", 1)];

    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var sleep = play.Target!.GetPower<SleepPower>();
        int removed = Math.Min(sleep?.Amount ?? 0, DynamicVars["RemoveSleep"].IntValue);
        bool woke = sleep?.Amount == removed;
        if (sleep != null) await PowerCmd.ModifyAmount(context, sleep, -removed, null, null);
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (woke) await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }
}
