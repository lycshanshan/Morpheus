using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class CribMobile : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Skills", 8), new PowerVar<SleepPower>(1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override bool ShowCounter => true;
    public override int DisplayAmount => SkillsPlayed;

    [SavedProperty]
    public int SkillsPlayed { get; set; }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Card.Owner != Owner || play.Card.Type != CardType.Skill) return;
        SkillsPlayed = (SkillsPlayed + 1) % DynamicVars["Skills"].IntValue;
        Status = SkillsPlayed == DynamicVars["Skills"].IntValue - 1 ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
        if (SkillsPlayed != 0 || KaltonTeam.For(Owner).RandomEnemy() is not { } enemy) return;
        Flash();
        await Dream.Sleep(context, enemy, DynamicVars["SleepPower"].IntValue, Owner.Creature, null);
    }
}
