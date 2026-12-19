namespace Morpheus;

[RegisterPower]
public sealed class StackedPower : KaltonFormPower
{
    protected override IEnumerable<DynamicVar> CanonicalVars => StackVars(2);
}
