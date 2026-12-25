namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
[RegisterDustyTomeCard(typeof(MorpheusCharacter))]
public sealed class DeepSlumber() : DreamCard(3, CardType.Power, CardRarity.Ancient, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Chance", 50), new IntVar("Sleep", DeepSlumberPower.SleepAmount)];

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<DeepSlumberPower>(context, DynamicVars["Chance"].IntValue);
    }
}
