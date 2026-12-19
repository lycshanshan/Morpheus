namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class TransmissionLoss() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Multiplier", 2)];

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override bool IsPlayable => Team.Living.Length > 0;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Team.Living.MaxBy(k => k.Creature.CurrentHp) is not { } unit) return;
        int block = unit.Creature.CurrentHp * DynamicVars["Multiplier"].IntValue;
        if (!IsUpgraded) await Team.Sacrifice(context, unit, play);
        await CreatureCmd.GainBlock(play.Target!, block, ValueProp.Move, play);
    }
}
