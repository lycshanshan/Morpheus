namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
[RegisterCharacterStarterCard(typeof(MorpheusCharacter), 1, Order = 30)]
public sealed class StripSoul() : BasicCard(1, CardType.Skill, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<TearSoulPower>(1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<TearSoulPower>(), HoverTipFactory.FromPower<WeakPower>(), Kalton.UnitTip];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) =>
        PowerCmd.Apply<TearSoulPower>(context, play.Target!, DynamicVars["TearSoulPower"].IntValue,
            Owner.Creature, this);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
