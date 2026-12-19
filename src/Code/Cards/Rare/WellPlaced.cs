namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class WellPlaced() : DreamCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(4, ValueProp.Move), new HitCountVar(3), new CardsVar(2), new PowerVar<TearSoulPower>(1)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<TearSoulPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue, DynamicVars.HitCount.IntValue);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        if (play.Target!.IsAlive)
            await PowerCmd.Apply<TearSoulPower>(context, play.Target, DynamicVars["TearSoulPower"].IntValue,
                Owner.Creature, this);
    }
}
