namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class NightWatch() : DreamCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10, ValueProp.Move), new EnergyVar(2), new CardsVar(2)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        bool asleep = play.Target!.HasPower<SleepPower>();
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (asleep && play.Target.IsDead)
        {
            await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
            await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        }
    }
}
