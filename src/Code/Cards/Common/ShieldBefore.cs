namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ShieldBefore() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("KaltonBlock", 1), new IntVar("Share", 50)];
    protected override void OnUpgrade() => DynamicVars["KaltonBlock"].UpgradeValueBy(1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<ExpectoPatronumPower>()];

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var unit in Team.Living)
            await CreatureCmd.GainBlock(unit.Creature, DynamicVars["KaltonBlock"].IntValue,
                ValueProp.Move, play, fast: true);
        await Gain<ExpectoPatronumPower>(context, DynamicVars["Share"].IntValue);
    }
}
