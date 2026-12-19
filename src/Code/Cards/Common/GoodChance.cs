namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class GoodChance() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<TearSoulPower>(1)];

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<TearSoulPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target!.HasPower<SleepPower>())
            await PowerCmd.Apply<TearSoulPower>(context, play.Target, DynamicVars["TearSoulPower"].IntValue,
                Owner.Creature, this);
    }
}
