namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class GhostDance() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WeakPower>(1), new CardsVar(1)];

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var targets = CombatState!.HittableEnemies.ToArray();
        await PowerCmd.Apply<WeakPower>(context, targets, DynamicVars.Weak.IntValue, Owner.Creature, this);
        await CardPileCmd.Draw(context, targets.Length * DynamicVars.Cards.IntValue, Owner);
    }
}
