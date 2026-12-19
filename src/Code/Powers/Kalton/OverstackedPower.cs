namespace Morpheus;

[RegisterPower]
public sealed class OverstackedPower : KaltonFormPower
{
    protected override IEnumerable<DynamicVar> CanonicalVars => StackVars(3);
}
