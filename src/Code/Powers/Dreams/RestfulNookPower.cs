namespace Morpheus;

[RegisterPower]
public sealed class RestfulNookPower : MorpheusPower
{
    internal const int Rate = 5;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Rate", Rate)];
}
