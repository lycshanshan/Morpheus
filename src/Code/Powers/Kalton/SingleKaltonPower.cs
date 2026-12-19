namespace Morpheus;

[RegisterPower]
public sealed class SingleKaltonPower : KaltonFormPower
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Hp", Kalton.BaseHp)];
}
