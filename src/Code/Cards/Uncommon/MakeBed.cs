namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class MakeBed() : DreamCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7, ValueProp.Move), new CardsVar(1), new IntVar("Kaltons", 1)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (Team.Living.Length > 0) await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        else await Team.Summon(context, DynamicVars["Kaltons"].IntValue);
    }
}
