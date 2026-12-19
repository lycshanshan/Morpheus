namespace Morpheus;

[RegisterPower]
public sealed class AnotherNapPower : MorpheusPower
{
    internal const int SleepAmount = 1;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Sleep", SleepAmount)];

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
}
