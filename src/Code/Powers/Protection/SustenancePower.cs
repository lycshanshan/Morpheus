namespace Morpheus;

[RegisterPower]
public sealed class SustenancePower : Protection
{
    public override PowerStackType StackType => PowerStackType.Single;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Rate", 100)];
    protected override string SmartDescriptionLocKey => DynamicVars["Rate"].IntValue < 100
        ? Id.Entry + ".upgradedSmartDescription" : base.SmartDescriptionLocKey;

    internal void Upgrade(int rate) => DynamicVars["Rate"].BaseValue = rate;
    internal int SharedDamage(int damage) => (int)(damage * DynamicVars["Rate"].BaseValue / 100);

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (cardSource is Sustenance { IsUpgraded: true })
            Upgrade(cardSource.DynamicVars["Rate"].IntValue);
        return Task.CompletedTask;
    }
}
