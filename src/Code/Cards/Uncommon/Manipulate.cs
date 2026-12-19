namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Manipulate() : DreamCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WaltzPower>(1)];

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<WaltzPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var enemy = play.Target!;
        int layers = enemy.GetPowerAmount<SleepPower>();
        if (layers > 0)
            await PowerCmd.Apply<WaltzPower>(context, enemy, layers * DynamicVars["WaltzPower"].IntValue,
                Owner.Creature, this);
    }
}
