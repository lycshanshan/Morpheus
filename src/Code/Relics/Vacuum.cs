using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class Vacuum : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<TearSoulPower>(1)];

    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<TearSoulPower>()];

    public override async Task BeforeCombatStart()
    {
        Flash();
        var hero = Owner.Creature;
        await PowerCmd.Apply<TearSoulPower>(new BlockingPlayerChoiceContext(), hero.CombatState!.HittableEnemies.ToArray(),
            DynamicVars["TearSoulPower"].IntValue, hero, null);
    }
}
