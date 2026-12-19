namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Bridge() : DreamCard(1, CardType.Attack, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12, ValueProp.Move), new CardsVar(1)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var target = CombatState!.HittableEnemies.MaxBy(c => c.CurrentHp);
        if (target != null) await CreatureCmd.Damage(context, target, DynamicVars.Damage.IntValue, ValueProp.Move, this, play);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }
}
