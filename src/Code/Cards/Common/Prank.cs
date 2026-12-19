namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Prank() : DreamCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8, ValueProp.Move), new IntVar("Bonus", 5)];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Bonus"].UpgradeValueBy(2);
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    internal bool IgnoreSleep { get; private set; }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        bool asleep = play.Target!.HasPower<SleepPower>();
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (!asleep || play.Target.IsDead) return;
        IgnoreSleep = true;
        try { await Hit(context, play, DynamicVars["Bonus"].IntValue); }
        finally { IgnoreSleep = false; }
    }
}
