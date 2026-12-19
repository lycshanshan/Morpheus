namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class HorrorMovie() : DreamCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10, ValueProp.Move), new PowerVar<BadDreamPower>(10)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var enemy in CombatState!.HittableEnemies.ToArray())
            await BadDream(context, enemy, DynamicVars["BadDreamPower"].IntValue);
        await Hit(context, play, DynamicVars.Damage.IntValue);
    }
}
