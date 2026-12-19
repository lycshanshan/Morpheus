namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ForceSummon() : DreamCard(0, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Extra", 0), new PowerVar<WeakPower>(2)];
    protected override void OnUpgrade() => DynamicVars["Extra"].UpgradeValueBy(1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<TearSoulPower>(), HoverTipFactory.FromPower<WeakPower>()];

    protected override bool HasEnergyCostX => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int amount = ResolveEnergyXValue() + DynamicVars["Extra"].IntValue;
        if (amount > 0) await PowerCmd.Apply<TearSoulPower>(context, play.Target!, amount, Owner.Creature, this);
        await Gain<WeakPower>(context, DynamicVars.Weak.IntValue);
    }
}
