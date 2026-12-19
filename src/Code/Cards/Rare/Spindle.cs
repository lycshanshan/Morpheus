namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Spindle() : DreamCard(3, CardType.Attack, CardRarity.Rare, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(16, ValueProp.Move)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.Static(StaticHoverTip.Stun)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Team.RandomEnemy() is not { } target) return;
        await CreatureCmd.Damage(context, target, DynamicVars.Damage.IntValue, ValueProp.Move, this, play);
        if (target.HasPower<SleepPower>()) await Dream.Stun(target);
    }
}
