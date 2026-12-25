namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class GoodChance() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<TearSoulPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int sleep = play.Target!.GetPowerAmount<SleepPower>();
        if (sleep > 0)
            await PowerCmd.Apply<TearSoulPower>(context, play.Target, sleep, Owner.Creature, this);
    }
}
