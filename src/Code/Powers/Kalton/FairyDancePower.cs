namespace Morpheus;

[RegisterPower]
public sealed class FairyDancePower : MorpheusPower
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Chance", 0), new IntVar("Bonus", 0)];
    protected override string SmartDescriptionLocKey => DynamicVars["Chance"].IntValue > 0
        ? Id.Entry + ".upgradedSmartDescription" : base.SmartDescriptionLocKey;

    public override Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this && amount > 0 && cardSource is FairyDance { IsUpgraded: true })
        {
            DynamicVars["Chance"].BaseValue = cardSource.DynamicVars["Chance"].BaseValue;
            DynamicVars["Bonus"].BaseValue = cardSource.DynamicVars["Bonus"].BaseValue;
        }
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEndEarly(PlayerChoiceContext context, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner)) return;
        int groups = Team.Living.Count(k => k.Count > 1);
        int extra = Team.Roll(DynamicVars["Chance"].IntValue) ? DynamicVars["Bonus"].IntValue : 0;
        await Team.Summon(context, groups * Amount + extra);
    }
}
