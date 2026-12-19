namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ComesYourLife() : DreamCard(1, CardType.Attack, CardRarity.Common, KaltonTarget.AnyEnemyOrOwn)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var result = await CreatureCmd.Damage(context, play.Target!, DynamicVars.Damage.IntValue, ValueProp.Move, this, play);
        if (play.Target!.Monster is Kalton)
            await CreatureCmd.GainBlock(Owner.Creature, result.Sum(r => r.TotalDamage), ValueProp.Unpowered, play);
    }
}
