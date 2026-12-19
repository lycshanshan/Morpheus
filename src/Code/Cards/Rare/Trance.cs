namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Trance() : DreamCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(4, ValueProp.Move), new IntVar("Replay", 2)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2);

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Block(play, DynamicVars.Block.IntValue);
        var prompt = new MegaCrit.Sts2.Core.Localization.LocString("cards", Id.Entry + ".selectionScreenPrompt");
        prompt.Add(DynamicVars["Replay"]);
        var prefs = new MegaCrit.Sts2.Core.CardSelection.CardSelectorPrefs(prompt, 1);
        var selected = (await CardSelectCmd.FromHand(context, Owner, prefs, null, this)).FirstOrDefault();
        if (selected == null) return;
        selected.BaseReplayCount += DynamicVars["Replay"].IntValue;
        CardCmd.Preview(selected);
    }
}
