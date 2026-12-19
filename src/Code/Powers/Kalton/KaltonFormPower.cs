namespace Morpheus;

public abstract class KaltonFormPower : MorpheusPower
{
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldPlayVfx => false;

    protected static IEnumerable<DynamicVar> StackVars(int count) =>
        [
            new IntVar("HpMultiplier", Kalton.HpMultiplier(count)),
            new IntVar("DamageMultiplier", Kalton.DamageMultiplier(count))
        ];
}
